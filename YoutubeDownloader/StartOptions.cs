using System;
using System.IO;

namespace YoutubeDownloader;

public partial class StartOptions
{
    // Overrides the directory that holds settings, the download queue and protected session data
    public string? DataDirectoryOverride { get; init; }

    public required bool IsAutoUpdateAllowed { get; init; }
}

public partial class StartOptions
{
    public static StartOptions Current { get; } =
        new()
        {
            DataDirectoryOverride =
                Environment.GetEnvironmentVariable("YOUTUBEDOWNLOADER_SETTINGS_PATH") is { } path
                && !string.IsNullOrWhiteSpace(path)
                    ? Path.EndsInDirectorySeparator(path) || Directory.Exists(path)
                        ? Path.GetFullPath(path)
                        : Path.GetDirectoryName(Path.GetFullPath(path))
                    : null,
            IsAutoUpdateAllowed = !(
                Environment.GetEnvironmentVariable("YOUTUBEDOWNLOADER_ALLOW_AUTO_UPDATE") is { } env
                && env.Equals("false", StringComparison.OrdinalIgnoreCase)
            ),
        };
}
