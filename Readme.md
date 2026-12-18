# YoutubeDownloader (custom build)

This is the custom version maintained in [MrHakan/YoutubeDownloader](https://github.com/MrHakan/YoutubeDownloader), based on [Tyrrrz/YoutubeDownloader](https://github.com/Tyrrrz/YoutubeDownloader).
Automatic updates are disabled by default. If enabled, they only install releases from the custom repository.
The links below refer to this custom app; the original project's attribution is retained.

## Build and run

Install the .NET 11 SDK and PowerShell 7 (`pwsh`), then run:

```powershell
dotnet run --project YoutubeDownloader/YoutubeDownloader.csproj
```

FFmpeg is downloaded and bundled automatically during the build. To create a standalone build:

```powershell
dotnet publish YoutubeDownloader/YoutubeDownloader.csproj -c Release -r win-x64 --self-contained true -o artifacts/custom-win-x64
pwsh -NoProfile -File scripts/Verify-Package.ps1 -PublishDir artifacts/custom-win-x64
```

Publishing for `osx-arm64` or `osx-x64` produces a `YoutubeDownloader.app` bundle in the output directory.

## Custom version 1.18.0

- Merged with the upstream Tyrrrz/YoutubeDownloader changes (.NET 11, Avalonia 12, new web view for sign-in, YoutubeExplode 6.6.4, channel resolution and quality fixes) while keeping the custom features below.
- macOS support: `.app` bundle for Apple Silicon (`osx-arm64`) and Intel (`osx-x64`), sign-in, remembered sessions protected by the macOS Keychain, and "Show file" in Finder.
- Custom FFmpeg path in Settings; if FFmpeg is missing (Bare packages), it can be downloaded automatically into the user data folder.
- Turkish and English interface, remembered download folder, editable video/audio profiles and quick downloads.
- Persistent download queue with ordering, duplicate detection and explicit restart of interrupted jobs.
- Fresh stream metadata on each attempt, up to three attempts for temporary connection errors, and cancelable resolution/downloads.
- Temporary output on the destination disk; an existing file is replaced only after the new download succeeds.
- Download/conversion stages, transfer speed, remaining time and warnings for unavailable optional subtitles or tags.
- Manual update consent showing the version and custom repository. New installations and migrated legacy settings keep automatic checks disabled.

Settings and queue data live in `%LOCALAPPDATA%\MrHakan\YoutubeDownloader` on Windows, `~/Library/Application Support/MrHakan/YoutubeDownloader` on macOS and `~/.local/share/MrHakan/YoutubeDownloader` on Linux. Set `YOUTUBEDOWNLOADER_SETTINGS_PATH` to use another folder. Existing `Settings.dat` preferences are migrated once. Persisted authentication cookies are encrypted for the current user (Windows DPAPI, macOS Keychain, or a key file readable only by the user on Linux) and are excluded from the settings JSON, queue and logs. Disable **Persist authentication session** or log out to remove the stored session. Sign-in on Linux needs WebKitGTK (for example `libwebkit2gtk-4.1`). Automatic update installation is Windows-only; set `YOUTUBEDOWNLOADER_ALLOW_AUTO_UPDATE=false` to disable it entirely.

For portable settings, start `YoutubeDownloader.exe --portable` or create an empty `portable.flag` beside the executable. Data is then stored in the adjacent `Data` folder, which must be writable. Interrupted downloads restart from the beginning after you select **Restart unfinished**, using fresh stream information. Profile resolution values are maximums; an explicitly selected single-video quality is required unless you choose another format.

### Running on macOS

The app is not notarized by Apple, so macOS blocks it after download ("damaged" or "unidentified developer").

1. Download `YoutubeDownloader.osx-arm64.zip` (Apple Silicon: M1/M2/M3/M4) or `YoutubeDownloader.osx-x64.zip` (Intel) and unzip it.
2. Move `YoutubeDownloader.app` to the Applications folder.
3. Open Terminal and run `xattr -dr com.apple.quarantine /Applications/YoutubeDownloader.app`.
4. Open the app normally. The same instructions are included in the package as `HOW_TO_RUN_ON_MACOS.txt`.

## Verification

```powershell
# Offline regression tests
dotnet run --project YoutubeDownloader.Tests --configuration Release

# Interface initialization and both languages (Windows, or Linux with a display)
dotnet run --project YoutubeDownloader.Tests --configuration Release -- --ui

# Explicit public YouTube integration tests: MP4, MP3, playlist and transfer cancellation
$env:PATH = "$PWD\YoutubeDownloader;$env:PATH"
dotnet run --project YoutubeDownloader.Tests --configuration Release -- --live
```

Normal tests do not contact YouTube. Live tests use public fixtures without login and report service failures separately. CI checks formatting, offline tests and package contents before publishing; `Verify-Package.ps1` produces `VERSION.json` and `SHA256SUMS.txt`. Live tests also have a separate manual workflow. Enable Discord release notifications only by setting your own `DISCORD_WEBHOOK` secret and `ENABLE_DISCORD_NOTIFICATIONS=true` repository variable.

See [development plan](GELISTIRME_PLANI.md) and [release notes](CHANGELOG.md). CI runs the offline tests on Windows, Linux and macOS, the interface check on Windows and Linux, and starts the packaged macOS app before publishing.

[![Status](https://img.shields.io/badge/status-maintenance-ffd700.svg)](https://github.com/Tyrrrz/.github/blob/master/docs/project-status.md)
[![Made in Ukraine](https://img.shields.io/badge/made_in-ukraine-ffd700.svg?labelColor=0057b7)](https://tyrrrz.me/ukraine)
[![Build](https://img.shields.io/github/actions/workflow/status/MrHakan/YoutubeDownloader/main.yml?branch=master)](https://github.com/MrHakan/YoutubeDownloader/actions)
[![Release](https://img.shields.io/github/release/MrHakan/YoutubeDownloader.svg)](https://github.com/MrHakan/YoutubeDownloader/releases)
[![Downloads](https://img.shields.io/github/downloads/MrHakan/YoutubeDownloader/total.svg)](https://github.com/MrHakan/YoutubeDownloader/releases)
[![Discord](https://img.shields.io/discord/869237470565392384?label=discord)](https://discord.gg/2SUWKFnHSm)

<table>
    <tr>
        <td width="99999" align="center">Development of this project is entirely funded by the community. <b><a href="https://tyrrrz.me/donate">Consider donating to support!</a></b></td>
    </tr>
</table>

<p align="center">
    <img src="favicon.png" alt="Icon" />
</p>

> **Made in 🇺🇦 Ukraine — [despite Russia's best efforts](https://tyrrrz.me/ukraine)**.
> Using this project or its source code comes with the implicit agreement that you condemn Russia's war of aggression against Ukraine, recognize Russia as a terrorist state, and support Ukraine's territorial integrity.

**YoutubeDownloader** is an application that lets you download videos from YouTube.
You can copy-paste the URL of any video, playlist, or channel and download it directly in a format of your choice.

**See also**:

- 📦 [YoutubeExplode](https://github.com/Tyrrrz/YoutubeExplode) — the library that powers this application
- 📖 [Reverse-Engineering YouTube](https://tyrrrz.me/blog/reverse-engineering-youtube-revisited) — article explaining the inner workings of YouTube

## Download

- 🟢 **[Custom releases](https://github.com/MrHakan/YoutubeDownloader/releases)**
- 🟠 [Custom CI build](https://github.com/MrHakan/YoutubeDownloader/actions/workflows/main.yml)

> [!NOTE]
> Community-maintained packages are published independently from this repository and may not always be up to date with the latest release.

> [!NOTE]
> If you're unsure which build is right for your system, consult with [this page](https://useragent.cc) to determine your OS and CPU architecture.

## Features

- Cross-platform graphical user interface
- Download videos by URL
- Download videos from playlists or channels
- Download videos by search query
- Selectable video quality and format
- Automatically embed audio tracks in alternative languages
- Automatically embed subtitles
- Automatically inject media tags
- Log in with a YouTube account to access private content

## Screenshots

| Active downloads | Queuing a single video | Queuing multiple videos |
| :---: | :---: | :---: |
| ![List](.assets/list.png) | ![Single](.assets/single.png) | ![Multiple](.assets/multiple.png) |
