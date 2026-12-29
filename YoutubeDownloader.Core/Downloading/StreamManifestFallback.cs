using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using PowerKit.Extensions;
using PowerKit.Json.Extensions;
using YoutubeExplode.Common;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.ClosedCaptions;
using YoutubeExplode.Videos.Streams;

namespace YoutubeDownloader.Core.Downloading;

internal partial class StreamManifestFallback(HttpClient http)
{
    private const string ClientName = "IOS_PRODUCER";
    private const string ClientVersion = "0.147.945";
    private const string DeviceModel = "iPhone16,2";
    private const string OsVersion = "18.3.2.22D82";

    private const string UserAgent =
        "com.google.ios.youtubeproducer/0.147.945 (iPhone16,2; U; CPU iOS 18_3_2 like Mac OS X;)";

    public async Task<StreamManifest?> TryResolveAsync(
        VideoId videoId,
        CancellationToken cancellationToken = default
    )
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://www.youtube.com/youtubei/v1/player"
        );
        request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        request.Content = new StringContent(
            JsonSerializer.Serialize(
                new
                {
                    videoId = videoId.Value,
                    contentCheckOk = true,
                    racyCheckOk = true,
                    context = new
                    {
                        client = new
                        {
                            clientName = ClientName,
                            clientVersion = ClientVersion,
                            deviceMake = "Apple",
                            deviceModel = DeviceModel,
                            osName = "iPhone",
                            osVersion = OsVersion,
                            hl = "en",
                            gl = "US",
                            utcOffsetMinutes = 0,
                        },
                    },
                }
            ),
            Encoding.UTF8,
            "application/json"
        );

        using var response = await http.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync(cancellationToken)
        );
        var playerResponse = json.RootElement;

        var status = playerResponse
            .GetPropertyOrNull("playabilityStatus")
            ?.GetPropertyOrNull("status")
            ?.GetStringOrNull();

        if (!string.Equals(status, "OK", StringComparison.OrdinalIgnoreCase))
            return null;

        var streamingData = playerResponse.GetPropertyOrNull("streamingData");
        if (streamingData is null)
            return null;

        var streams = new List<IStreamInfo>();

        foreach (var format in GetFormats(streamingData.Value))
        {
            var stream = TryCreateStreamInfo(format);
            if (stream is not null)
                streams.Add(stream);
        }

        return streams.Count > 0 ? new StreamManifest(streams) : null;
    }

    private static IEnumerable<JsonElement> GetFormats(JsonElement streamingData)
    {
        if (
            streamingData.GetPropertyOrNull("formats") is { ValueKind: JsonValueKind.Array } formats
        )
        {
            foreach (var format in formats.EnumerateArray())
                yield return format;
        }

        if (
            streamingData.GetPropertyOrNull("adaptiveFormats") is
            { ValueKind: JsonValueKind.Array } adaptiveFormats
        )
        {
            foreach (var format in adaptiveFormats.EnumerateArray())
                yield return format;
        }
    }

    private static IStreamInfo? TryCreateStreamInfo(JsonElement format)
    {
        var url = format.GetPropertyOrNull("url")?.GetStringOrNull();
        if (string.IsNullOrWhiteSpace(url))
            return null;

        // Cipher-protected streams require the player's decipher function, which this
        // fallback client does not provide.
        if (
            format.GetPropertyOrNull("signatureCipher") is not null
            || format.GetPropertyOrNull("cipher") is not null
        )
        {
            return null;
        }

        var mimeType = format.GetPropertyOrNull("mimeType")?.GetStringOrNull();
        if (string.IsNullOrWhiteSpace(mimeType))
            return null;

        var containerName = mimeType.SubstringUntil(";").SubstringAfter("/");
        if (string.IsNullOrWhiteSpace(containerName))
            return null;

        var codecs = mimeType.Contains("codecs=\"", StringComparison.Ordinal)
            ? mimeType.SubstringAfter("codecs=\"").SubstringUntil("\"")
            : "";

        var isAudioOnly = mimeType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase);
        var audioCodec = isAudioOnly ? codecs : codecs.SubstringAfter(", ");
        var videoCodec = isAudioOnly ? "" : codecs.SubstringUntil(", ");

        if (string.IsNullOrWhiteSpace(audioCodec) && string.IsNullOrWhiteSpace(videoCodec))
            return null;

        var container = new Container(containerName);
        var size = new FileSize(
            format
                .GetPropertyOrNull("contentLength")
                ?.GetStringOrNull()
                ?.Pipe(s => long.ParseOrNull(s, CultureInfo.InvariantCulture))
                ?? ParseContentLengthFromUrl(url)
                ?? 0
        );
        var bitrate = new Bitrate(format.GetPropertyOrNull("bitrate")?.GetInt64OrNull() ?? 0);

        var audioTrack = format.GetPropertyOrNull("audioTrack");
        var audioLanguageCode = audioTrack
            ?.GetPropertyOrNull("id")
            ?.GetStringOrNull()
            ?.SubstringUntil(".");
        var audioLanguageName = audioTrack?.GetPropertyOrNull("displayName")?.GetStringOrNull();
        var isAudioLanguageDefault = audioTrack
            ?.GetPropertyOrNull("audioIsDefault")
            ?.GetBooleanOrNull();

        Language? audioLanguage = !string.IsNullOrWhiteSpace(audioLanguageCode)
            ? new Language(audioLanguageCode, audioLanguageName ?? audioLanguageCode)
            : null;

        if (!string.IsNullOrWhiteSpace(videoCodec))
        {
            var framerate = format.GetPropertyOrNull("fps")?.GetInt32OrNull() ?? 24;
            var videoQuality = ParseVideoQuality(format, framerate);
            var width = format.GetPropertyOrNull("width")?.GetInt32OrNull();
            var height = format.GetPropertyOrNull("height")?.GetInt32OrNull();
            var resolution = new Resolution(
                width ?? videoQuality.MaxHeight * 16 / 9,
                height ?? videoQuality.MaxHeight
            );

            if (!string.IsNullOrWhiteSpace(audioCodec))
            {
                return new MuxedStreamInfo(
                    url,
                    container,
                    size,
                    bitrate,
                    audioCodec,
                    audioLanguage,
                    isAudioLanguageDefault,
                    videoCodec,
                    videoQuality,
                    resolution,
                    false
                );
            }

            return new VideoOnlyStreamInfo(
                url,
                container,
                size,
                bitrate,
                videoCodec,
                videoQuality,
                resolution,
                false
            );
        }

        return new AudioOnlyStreamInfo(
            url,
            container,
            size,
            bitrate,
            audioCodec,
            audioLanguage,
            isAudioLanguageDefault
        );
    }

    private static VideoQuality ParseVideoQuality(JsonElement format, int framerate)
    {
        var label = format.GetPropertyOrNull("qualityLabel")?.GetStringOrNull();
        if (!string.IsNullOrWhiteSpace(label))
        {
            var match = Regex.Match(label, @"^(\d+)");
            if (
                match.Success
                && int.TryParse(
                    match.Groups[1].Value,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var maxHeight
                )
            )
            {
                return new VideoQuality(label, maxHeight, framerate);
            }
        }

        return new VideoQuality(
            format.GetPropertyOrNull("height")?.GetInt32OrNull() ?? 0,
            framerate
        );
    }

    private static long? ParseContentLengthFromUrl(string url)
    {
        var match = Regex.Match(url, @"[?&]clen=(\d+)");
        return
            match.Success
            && long.TryParse(
                match.Groups[1].Value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var length
            )
            ? length
            : null;
    }
}
