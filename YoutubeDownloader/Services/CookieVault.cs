using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text.Json;

namespace YoutubeDownloader.Services;

public static class CookieVault
{
    private record SavedCookie(
        string Name,
        string Value,
        string Path,
        string Domain,
        DateTime Expires,
        bool Secure,
        bool HttpOnly
    );

    [StructLayout(LayoutKind.Sequential)]
    private struct Blob
    {
        public int Length;
        public IntPtr Data;
    }

    [DllImport("crypt32.dll", SetLastError = true)]
    private static extern bool CryptProtectData(
        ref Blob input,
        string? description,
        IntPtr entropy,
        IntPtr reserved,
        IntPtr prompt,
        int flags,
        out Blob output
    );

    [DllImport("crypt32.dll", SetLastError = true)]
    private static extern bool CryptUnprotectData(
        ref Blob input,
        IntPtr description,
        IntPtr entropy,
        IntPtr reserved,
        IntPtr prompt,
        int flags,
        out Blob output
    );

    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr pointer);

    private static byte[] Transform(byte[] bytes, bool protect, string vaultPath)
    {
        if (!OperatingSystem.IsWindows())
            return protect ? Seal(bytes, vaultPath) : Unseal(bytes, vaultPath);
        var input = new Blob { Length = bytes.Length, Data = Marshal.AllocHGlobal(bytes.Length) };
        var output = new Blob();
        try
        {
            Marshal.Copy(bytes, 0, input.Data, bytes.Length);
            var success = protect
                ? CryptProtectData(
                    ref input,
                    null,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    1,
                    out output
                )
                : CryptUnprotectData(
                    ref input,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    1,
                    out output
                );
            if (!success)
                throw new CryptographicException(Marshal.GetLastWin32Error());
            var result = new byte[output.Length];
            Marshal.Copy(output.Data, result, 0, result.Length);
            return result;
        }
        finally
        {
            Marshal.Copy(new byte[bytes.Length], 0, input.Data, bytes.Length);
            Marshal.FreeHGlobal(input.Data);
            if (output.Data != IntPtr.Zero)
                LocalFree(output.Data);
            CryptographicOperations.ZeroMemory(bytes);
        }
    }

    public static void Save(string path, IReadOnlyList<Cookie>? cookies)
    {
        if (cookies?.Count is not > 0)
        {
            File.Delete(path);
            return;
        }
        var bytes = JsonSerializer.SerializeToUtf8Bytes(
            cookies.Select(c => new SavedCookie(
                c.Name,
                c.Value,
                c.Path,
                c.Domain,
                c.Expires,
                c.Secure,
                c.HttpOnly
            ))
        );
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        try
        {
            File.WriteAllBytes(temporary, Transform(bytes, true, path));
            File.Move(temporary, path, true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }

    public static IReadOnlyList<Cookie>? Load(string path)
    {
        if (!File.Exists(path))
            return null;
        if (new FileInfo(path).Length > 1024 * 1024)
            throw new IOException("Cookie vault is too large.");
        byte[] bytes;
        try
        {
            bytes = Transform(File.ReadAllBytes(path), false, path);
        }
        catch (CryptographicException)
        {
            // The session was protected for another user, machine or key; treat it as signed out
            File.Delete(path);
            return null;
        }
        try
        {
            return JsonSerializer
                .Deserialize<SavedCookie[]>(bytes)
                ?.Select(c => new Cookie(c.Name, c.Value, c.Path, c.Domain)
                {
                    Expires = c.Expires,
                    Secure = c.Secure,
                    HttpOnly = c.HttpOnly,
                })
                .Where(c => !c.Expired)
                .ToArray();
        }
        finally
        {
            CryptographicOperations.ZeroMemory(bytes);
        }
    }

    // On macOS and Linux there is no DPAPI. The cookies are encrypted with AES-GCM using a
    // random per-user key that is kept in the macOS Keychain when available, or otherwise in
    // a key file next to the vault that only the current user can read.
    private const string KeychainService = "io.github.MrHakan.YoutubeDownloader";
    private const string KeychainAccount = "auth-vault-key";
    private const int NonceSize = 12;
    private const int TagSize = 16;

    [UnsupportedOSPlatform("windows")]
    private static byte[] Seal(byte[] bytes, string vaultPath)
    {
        var key = GetOrCreateKey(vaultPath, true)!;
        try
        {
            var result = new byte[NonceSize + TagSize + bytes.Length];
            RandomNumberGenerator.Fill(result.AsSpan(0, NonceSize));
            using var aes = new AesGcm(key, TagSize);
            aes.Encrypt(
                result.AsSpan(0, NonceSize),
                bytes,
                result.AsSpan(NonceSize + TagSize),
                result.AsSpan(NonceSize, TagSize)
            );
            return result;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(bytes);
        }
    }

    [UnsupportedOSPlatform("windows")]
    private static byte[] Unseal(byte[] bytes, string vaultPath)
    {
        if (bytes.Length < NonceSize + TagSize)
            throw new CryptographicException("Cookie vault is corrupted.");
        var key = GetOrCreateKey(vaultPath, false)
            ?? throw new CryptographicException("Cookie vault key is missing.");
        try
        {
            var result = new byte[bytes.Length - NonceSize - TagSize];
            using var aes = new AesGcm(key, TagSize);
            aes.Decrypt(
                bytes.AsSpan(0, NonceSize),
                bytes.AsSpan(NonceSize + TagSize),
                bytes.AsSpan(NonceSize, TagSize),
                result
            );
            return result;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    [UnsupportedOSPlatform("windows")]
    private static byte[]? GetOrCreateKey(string vaultPath, bool create)
    {
        if (OperatingSystem.IsMacOS())
        {
            if (
                TryRunSecurity(
                    ["find-generic-password", "-s", KeychainService, "-a", KeychainAccount, "-w"],
                    out var stored
                ) && TryParseKey(stored) is { } keychainKey
            )
                return keychainKey;

            if (create)
            {
                var key = RandomNumberGenerator.GetBytes(32);
                if (
                    TryRunSecurity(
                        [
                            "add-generic-password",
                            "-U",
                            "-s",
                            KeychainService,
                            "-a",
                            KeychainAccount,
                            "-w",
                            Convert.ToHexString(key),
                        ],
                        out _
                    )
                )
                    return key;
                CryptographicOperations.ZeroMemory(key);
            }
        }

        var keyPath = Path.Combine(Path.GetDirectoryName(vaultPath)!, "auth.key");
        if (File.Exists(keyPath) && TryParseKey(File.ReadAllText(keyPath)) is { } fileKey)
            return fileKey;
        if (!create)
            return null;

        var newKey = RandomNumberGenerator.GetBytes(32);
        Directory.CreateDirectory(Path.GetDirectoryName(keyPath)!);
        using (
            var stream = new FileStream(
                keyPath,
                new FileStreamOptions
                {
                    Mode = FileMode.Create,
                    Access = FileAccess.Write,
                    UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite,
                }
            )
        )
        using (var writer = new StreamWriter(stream))
            writer.Write(Convert.ToHexString(newKey));
        File.SetUnixFileMode(keyPath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        return newKey;
    }

    private static byte[]? TryParseKey(string? value)
    {
        try
        {
            var key = Convert.FromHexString(value?.Trim() ?? "");
            return key.Length == 32 ? key : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static bool TryRunSecurity(string[] arguments, out string output)
    {
        output = "";
        try
        {
            var startInfo = new ProcessStartInfo("/usr/bin/security")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var argument in arguments)
                startInfo.ArgumentList.Add(argument);
            using var process = Process.Start(startInfo);
            if (process is null)
                return false;
            // Read asynchronously so that a stuck process cannot block the caller
            var stdout = process.StandardOutput.ReadToEndAsync();
            _ = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(10_000))
            {
                process.Kill(true);
                return false;
            }
            output = stdout.GetAwaiter().GetResult();
            return process.ExitCode == 0;
        }
        catch (Exception ex)
            when (ex
                    is System.ComponentModel.Win32Exception
                        or InvalidOperationException
                        or IOException
            )
        {
            return false;
        }
    }
}
