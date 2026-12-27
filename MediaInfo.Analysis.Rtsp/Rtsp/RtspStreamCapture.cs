#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using MediaInfo.Analysis.Rtsp.Rtp;
using MediaInfo.Analysis.Rtsp.Sdp;

namespace MediaInfo.Analysis.Rtsp.Rtsp;

/// <summary>
/// What a capture of an RTSP stream produced.
/// </summary>
internal sealed class RtspCapture : IDisposable
{
  /// <summary>Gets or sets the session the server described.</summary>
  public SessionDescription Session { get; set; } = new();

  /// <summary>Gets or sets the elementary stream that was rebuilt from the media packets.</summary>
  public MemoryStream ElementaryStream { get; set; } = new();

  /// <summary>Gets or sets the encoding of the video track, as the session named it.</summary>
  public string? VideoEncoding { get; set; }

  /// <summary>Gets or sets how long media was actually captured for.</summary>
  public TimeSpan Elapsed { get; set; }

  /// <summary>Gets or sets the number of media packets that were read.</summary>
  public int PacketsRead { get; set; }

  /// <summary>Gets or sets a value indicating whether something of the current access unit has been rebuilt.</summary>
  public bool FrameStarted { get; set; }

  /// <summary>Gets or sets the number of complete access units that were rebuilt.</summary>
  public int FramesRebuilt { get; set; }

  /// <summary>Gets or sets the number of access units that were dropped because a fragment went missing.</summary>
  public int FramesDropped { get; set; }

  /// <inheritdoc />
  public void Dispose() => ElementaryStream.Dispose();
}

/// <summary>
/// Connects to an RTSP stream, plays it briefly and rebuilds what it carried into an elementary stream.
/// </summary>
/// <remarks>
/// Only the video track is set up. The audio track is described from the session description rather than played,
/// because an elementary audio stream would need a second capture and a container to be described alongside video,
/// and the session already states its encoding, sample rate and channel count.
/// </remarks>
internal static class RtspStreamCapture
{
  private const byte MediaChannel = 0;

  /// <summary>
  /// Captures a stream.
  /// </summary>
  /// <param name="uri">The location of the stream.</param>
  /// <param name="options">How much to capture.</param>
  /// <param name="cancellationToken">The token that abandons the capture.</param>
  /// <returns>Returns what the capture produced.</returns>
  /// <exception cref="RtspProtocolException">The server refused a request or does not offer a usable track.</exception>
  public static async Task<RtspCapture> CaptureAsync(
    Uri uri,
    RtspAnalysisOptions options,
    CancellationToken cancellationToken)
  {
    var credentials = options.Credentials ?? CredentialsFrom(uri);
    using var connection = new RtspConnection(
      uri,
      credentials,
      options.UserAgent,
      options.ReceiveTimeout,
      options.AllowBasicAuthentication);

    await connection.ConnectAsync(options.ConnectTimeout, cancellationToken).ConfigureAwait(false);

    var describe = await connection
      .SendAsync("DESCRIBE", connection.ControlUri, [new("Accept", "application/sdp")], cancellationToken)
      .ConfigureAwait(false);

    if (!describe.IsSuccess)
    {
      throw Refused("DESCRIBE", describe);
    }

    var session = SessionDescription.Parse(describe.Body);
    var video = session.Video
      ?? throw new RtspProtocolException("The session offers no video track to describe.");

    var capture = new RtspCapture
    {
      Session = session,
      VideoEncoding = video.PrimaryRtpMap?.Encoding
    };

    var baseUri = describe.Header("Content-Base") ?? describe.Header("Content-Location") ?? connection.ControlUri;
    var trackUri = ResolveControlUri(baseUri, video.Control);

    // What is played and torn down is the session as a whole.
    var sessionUri = ResolveControlUri(baseUri, session.Control);

    var setup = await connection
      .SendAsync(
        "SETUP",
        trackUri,
        [new("Transport", $"RTP/AVP/TCP;unicast;interleaved={MediaChannel}-{MediaChannel + 1}")],
        cancellationToken)
      .ConfigureAwait(false);

    if (!setup.IsSuccess)
    {
      throw Refused("SETUP", setup);
    }

    var play = await connection
      .SendAsync("PLAY", sessionUri, [new("Range", "npt=0.000-")], cancellationToken)
      .ConfigureAwait(false);

    if (!play.IsSuccess)
    {
      throw Refused("PLAY", play);
    }

    try
    {
      await ReadAsync(connection, video, ChannelOf(setup.Header("Transport")), capture, options, cancellationToken).ConfigureAwait(false);
    }
    finally
    {
      await TearDownAsync(connection, sessionUri, cancellationToken).ConfigureAwait(false);
    }

    capture.ElementaryStream.Position = 0;
    return capture;
  }

  // A server may move the media to other channels than the ones it was asked for.
  private static int ChannelOf(string? transport)
  {
    foreach (var part in (transport ?? string.Empty).Split(';'))
    {
      var pair = part.Trim().Split('=');
      if (pair.Length == 2 && pair[0].Equals("interleaved", StringComparison.OrdinalIgnoreCase) &&
          int.TryParse(pair[1].Split('-')[0], NumberStyles.None, CultureInfo.InvariantCulture, out var channel))
      {
        return channel;
      }
    }

    return MediaChannel;
  }

  private static RtspProtocolException Refused(string method, RtspResponse response)
  {
    var exception = new RtspProtocolException(
      $"The server answered {method} with {response.StatusCode} {response.ReasonPhrase}.");

    // RetryingAnalyzer reads this: its assembly cannot name the types of this one.
    exception.Data["StatusCode"] = response.StatusCode;
    return exception;
  }

  // RtpPacket is a ref struct, so it is handled outside the async method: a Debug build keeps async locals alive across awaits.
  private static void Consume(byte[] data, int payloadType, RtspCapture capture, VideoDepacketizer depacketizer)
  {
    if (!RtpPacket.TryParse(data, out var packet) || (payloadType >= 0 && packet.PayloadType != payloadType))
    {
      return;
    }

    capture.PacketsRead++;
    var written = capture.ElementaryStream.Length;
    depacketizer.Write(capture.ElementaryStream, packet);
    capture.FrameStarted |= capture.ElementaryStream.Length > written;

    // The marker bit ends an access unit, which is the unit a frame count is meaningful in.
    if (packet.Marker && capture.FrameStarted)
    {
      capture.FramesRebuilt++;
      capture.FrameStarted = false;
    }
  }

  private static async Task ReadAsync(
    RtspConnection connection,
    SdpMedia video,
    int channel,
    RtspCapture capture,
    RtspAnalysisOptions options,
    CancellationToken cancellationToken)
  {
    var depacketizer = CreateDepacketizer(capture.VideoEncoding)
      ?? throw new RtspProtocolException(
        $"The video track is {capture.VideoEncoding ?? "of an unnamed encoding"}, " +
        "and only H264 and H265 are rebuilt today.");

    // With a decoding order difference above zero, H.265 payloads carry decoding order numbers that the depacketizer does
    // not read, so the units it rebuilt would be wrong without anything saying so.
    if (depacketizer is H265Depacketizer &&
        int.TryParse(video.GetFormatParameter("sprop-max-don-diff"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var decodingOrderDifference) &&
        decodingOrderDifference > 0)
    {
      throw new RtspProtocolException(
        "The H265 stream uses decoding order numbers (sprop-max-don-diff above zero), which are not supported.");
    }

    // A unit larger than the whole capture is of no use to the analysis.
    depacketizer.MaximumFragmentSize = options.MaximumCaptureBytes;

    // The session usually carries the parameter sets, so the stream starts with what decodes it even when the
    // capture happens to begin between key frames.
    foreach (var parameterSet in ParameterSetsOf(video))
    {
      depacketizer.WriteParameterSet(capture.ElementaryStream, parameterSet);
    }

    var payloadType = video.PrimaryPayloadType;
    var clock = Stopwatch.StartNew();

    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    deadline.CancelAfter(options.CaptureDuration);

    try
    {
      while (true)
      {
        if (capture.ElementaryStream.Length >= options.MaximumCaptureBytes)
        {
          break;
        }

        if (options.SufficientFrameCount > 0 && capture.FramesRebuilt >= options.SufficientFrameCount)
        {
          break;
        }

        var block = await connection.ReadBlockAsync(deadline.Token).ConfigureAwait(false);
        if (block is not { } media)
        {
          break;
        }

        if (media.Channel != channel)
        {
          continue;
        }

        Consume(media.Data, payloadType, capture, depacketizer);
      }
    }
    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
    {
      // The capture window closed, which is how a capture of a live stream normally ends.
    }

    depacketizer.Reset();

    clock.Stop();
    capture.Elapsed = clock.Elapsed;
    capture.FramesDropped = depacketizer.UnitsDropped;
  }

  private static async Task TearDownAsync(RtspConnection connection, string uri, CancellationToken cancellationToken)
  {
    try
    {
      // Best effort: a server that has already gone away does not make the capture any less valid.
      using var brief = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
      brief.CancelAfter(TimeSpan.FromSeconds(1));
      await connection.SendAsync("TEARDOWN", uri, null, brief.Token).ConfigureAwait(false);
    }
    catch (Exception exception) when (exception is IOException or OperationCanceledException or SocketException)
    {
    }
  }

  /// <summary>
  /// Creates the depacketizer that rebuilds the given encoding, or nothing when it is one we do not rebuild.
  /// </summary>
  internal static VideoDepacketizer? CreateDepacketizer(string? encoding) =>
    encoding?.ToUpperInvariant() switch
    {
      "H264" => new H264Depacketizer(),
      "H265" or "HEVC" => new H265Depacketizer(),
      _ => null
    };

  /// <summary>
  /// Reads the parameter sets the session carries, so that the stream can start with what decodes it.
  /// </summary>
  /// <remarks>
  /// H.264 lists them all under one parameter, while H.265 gives each kind its own. Either way a parameter may hold
  /// several sets separated by commas, and an entry that is not valid base64 is skipped rather than failing the lot.
  /// </remarks>
  internal static IEnumerable<byte[]> ParameterSetsOf(SdpMedia video)
  {
    var encoding = video.PrimaryRtpMap?.Encoding?.ToUpperInvariant();
    var parameters = encoding is "H265" or "HEVC"
      ? new[] { "sprop-vps", "sprop-sps", "sprop-pps" }
      : ["sprop-parameter-sets"];

    foreach (var parameter in parameters)
    {
      var sets = video.GetFormatParameter(parameter);
      if (string.IsNullOrEmpty(sets))
      {
        continue;
      }

      foreach (var encoded in sets!.Split(','))
      {
        var trimmed = encoded.Trim();
        if (trimmed.Length == 0)
        {
          continue;
        }

        byte[] decoded;
        try
        {
          decoded = Convert.FromBase64String(trimmed);
        }
        catch (FormatException)
        {
          continue;
        }

        if (decoded.Length > 0)
        {
          yield return decoded;
        }
      }
    }
  }

  internal static string ResolveControlUri(string baseUri, string? control)
  {
    if (string.IsNullOrEmpty(control) || control == "*")
    {
      return baseUri;
    }

    // Without the scheme separator a value is relative: on Linux and macOS "/track1" also parses as a file.
    if (control!.IndexOf("://", StringComparison.Ordinal) >= 0 && Uri.TryCreate(control, UriKind.Absolute, out var absolute))
    {
      return absolute.AbsoluteUri;
    }

    if (control[0] == '/')
    {
      return new Uri(new Uri(baseUri), new Uri(control, UriKind.Relative)).AbsoluteUri;
    }

    return baseUri.EndsWith("/", StringComparison.Ordinal)
      ? baseUri + control
      : baseUri + "/" + control;
  }

  private static NetworkCredential? CredentialsFrom(Uri uri)
  {
    if (string.IsNullOrEmpty(uri.UserInfo))
    {
      return null;
    }

    var separator = uri.UserInfo.IndexOf(':');
    return separator < 0
      ? new NetworkCredential(Uri.UnescapeDataString(uri.UserInfo), string.Empty)
      : new NetworkCredential(
        Uri.UnescapeDataString(uri.UserInfo.Substring(0, separator)),
        Uri.UnescapeDataString(uri.UserInfo.Substring(separator + 1)));
  }
}
