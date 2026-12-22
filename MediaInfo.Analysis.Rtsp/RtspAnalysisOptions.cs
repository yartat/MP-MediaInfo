#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using System.Net;

namespace MediaInfo.Analysis.Rtsp;

/// <summary>
/// Describes how much of an RTSP stream is captured before it is described.
/// </summary>
/// <remarks>
/// A live stream has no end, so the capture has to be bounded. It stops at whichever limit is reached first, and the
/// defaults are chosen to be long enough for a camera to send a key frame and short enough that describing a stream
/// still feels immediate.
/// </remarks>
public sealed class RtspAnalysisOptions
{
  private string _userAgent = "MP-MediaInfo";

  /// <summary>
  /// Gets the default options.
  /// </summary>
  public static RtspAnalysisOptions Default => new();

  /// <summary>
  /// Gets or sets how long media is captured for.
  /// </summary>
  /// <value>The default value is three seconds.</value>
  public TimeSpan CaptureDuration { get; set; } = TimeSpan.FromSeconds(3);

  /// <summary>
  /// Gets or sets the greatest number of bytes of elementary stream to capture.
  /// </summary>
  /// <value>The default value is 8 megabytes.</value>
  public int MaximumCaptureBytes { get; set; } = 8 * 1024 * 1024;

  /// <summary>
  /// Gets or sets the number of complete access units after which the capture may stop early.
  /// </summary>
  /// <remarks>
  /// A handful of frames is enough for the library to describe the video. Set the value to 0 to always capture for
  /// the whole duration, which measures the frame rate and bitrate more accurately.
  /// </remarks>
  /// <value>The default value is 60.</value>
  public int SufficientFrameCount { get; set; } = 60;

  /// <summary>
  /// Gets or sets how long the connection may take to open.
  /// </summary>
  /// <value>The default value is five seconds.</value>
  public TimeSpan ConnectTimeout { get; set; } = TimeSpan.FromSeconds(5);

  /// <summary>
  /// Gets or sets how long a single read may take before the stream is considered dead.
  /// </summary>
  /// <value>The default value is five seconds.</value>
  public TimeSpan ReceiveTimeout { get; set; } = TimeSpan.FromSeconds(5);

  /// <summary>
  /// Gets or sets the credentials to answer an authentication challenge with.
  /// </summary>
  /// <remarks>
  /// Credentials given in the location itself are used when this is not set, so that a caller can pass one URL and
  /// nothing else.
  /// <para>
  /// Credentials set here are offered to whichever server each analyzed location names, and RTSP sends them over an
  /// unencrypted connection. Do not set them on an analyzer that is given locations from others.
  /// </para>
  /// </remarks>
  public NetworkCredential? Credentials { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether a server may be answered with basic authentication.
  /// </summary>
  /// <remarks>
  /// Basic authentication sends the user name and the password encoded but not protected, and the connection is not
  /// encrypted, so anyone on the path can read them. Digest authentication does not have that problem and is always
  /// preferred when a server offers it. Set the value to <see langword="false"/> to refuse servers that offer only basic.
  /// </remarks>
  /// <value>The default value is <see langword="true"/>, because many cameras offer nothing else.</value>
  public bool AllowBasicAuthentication { get; set; } = true;

  /// <summary>
  /// Gets or sets the user agent the server is told about.
  /// </summary>
  /// <exception cref="ArgumentException">The value is empty or holds a line break.</exception>
  public string UserAgent
  {
    get => _userAgent;
    set => _userAgent = !string.IsNullOrEmpty(value) && value.IndexOfAny(['\r', '\n']) < 0
      ? value
      : throw new ArgumentException("The value must be a single non-empty line.", nameof(value));
  }
}
