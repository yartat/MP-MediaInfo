#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using MediaInfo.Model;

namespace MediaInfo.Builder
{
  /// <summary>
  /// Builds the HDR properties of a video stream, including the Dolby Vision metadata.
  /// </summary>
  /// <param name="info">The media information source.</param>
  /// <param name="streamPosition">The position of the video stream within the media information.</param>
  internal class HdrInfoBuilder(IMediaInfoReader info, int streamPosition)
  {
    /// <summary>
    /// Builds the HDR properties of the video stream.
    /// </summary>
    /// <returns>Returns the HDR properties. The format is <see cref="Hdr.None"/> when the stream is not HDR.</returns>
    public HdrInfo Build() => new()
    {
      Format = GetFormat(),
      Commercial = Get(NativeMethods.Video.Video_HDR_Format_Commercial),
      Version = Get(NativeMethods.Video.Video_HDR_Format_Version),
      Profile = Get(NativeMethods.Video.Video_HDR_Format_Profile),
      Level = Get(NativeMethods.Video.Video_HDR_Format_Level),
      Settings = Get(NativeMethods.Video.Video_HDR_Format_Settings),
      Compression = Get(NativeMethods.Video.Video_HDR_Format_Compression),
      Compatibility = Get(NativeMethods.Video.Video_HDR_Format_Compatibility),
      MasteringDisplayColorPrimaries = Get(NativeMethods.Video.Video_MasteringDisplay_ColorPrimaries),
      MasteringDisplayLuminance = Get(NativeMethods.Video.Video_MasteringDisplay_Luminance),
      MaxCll = Get(NativeMethods.Video.Video_MaxCLL),
      MaxFall = Get(NativeMethods.Video.Video_MaxFALL),
      DolbyVision = GetDolbyVision()
    };

    private Hdr GetFormat()
    {
      foreach (var parameter in new[]
               {
                 NativeMethods.Video.Video_HDR_Format,
                 NativeMethods.Video.Video_HDR_Format_Compatibility,
                 NativeMethods.Video.Video_transfer_characteristics
               })
      {
        if (HdrUtils.TryGetHdr(Get(parameter), out var format) && format != Hdr.None)
        {
          return format;
        }
      }

      return Hdr.None;
    }

    private DolbyVisionInfo? GetDolbyVision()
    {
      var fields = ReadDolbyVisionFields();
      string Get(DolbyVisionField field) =>
        fields.TryGetValue(field.ToParameterName(), out var value) ? value : string.Empty;

      // The value of these fields is only the first number; the text to display lists all of them, with their unit.
      string Displayed(DolbyVisionField field) =>
        fields.TryGetValue(field.ToParameterName() + "/String", out var value) ? value : Get(field);

      var summary = Get(DolbyVisionField.Summary);
      if (summary.Length == 0)
      {
        return null;
      }

      return new DolbyVisionInfo
      {
        Summary = summary,
        Profile = Get(DolbyVisionField.Profile),
        EnhancementLayer = Get(DolbyVisionField.EnhancementLayer),
        BitDepth = Get(DolbyVisionField.BitDepth),
        BaseLayerColorRange = Get(DolbyVisionField.BaseLayer_ColorRange),
        CmVersion = Get(DolbyVisionField.CMVersion),
        DmVersion = Get(DolbyVisionField.DMVersion),
        MasteringDisplayName = Get(DolbyVisionField.MasteringDisplay_Name),
        MasteringDisplayId = Get(DolbyVisionField.MasteringDisplay_ID),
        MasteringDisplayColorPrimaries = Get(DolbyVisionField.MasteringDisplay_ColorPrimaries),
        MasteringDisplayLuminance = Get(DolbyVisionField.MasteringDisplay_Luminance),
        MasteringDisplayDiagonal = Get(DolbyVisionField.MasteringDisplay_Diagonal),
        TargetDisplays = string.Join(
          " / ",
          new[]
          {
            Get(DolbyVisionField.TargetDisplays),
            Get(DolbyVisionField.TargetDisplays_CM29),
            Get(DolbyVisionField.TargetDisplays_CM40)
          }.Where(x => x.Length > 0).ToArray()),
        MaxCllLevel6 = Displayed(DolbyVisionField.MaxCLL_Level6),
        MaxFallLevel6 = Displayed(DolbyVisionField.MaxFALL_Level6),
        ActiveArea = Get(DolbyVisionField.ActiveArea),
        ActiveDisplayAspectRatio = Get(DolbyVisionField.Active_DisplayAspectRatio),
        ContentType = Get(DolbyVisionField.Content_Type),
        WhitePoint = Get(DolbyVisionField.WhitePoint),
        ReferenceMode = Get(DolbyVisionField.ReferenceMode),
        MasteringDisplayLuminanceHdr10 = Get(DolbyVisionField.MasteringDisplay_Luminance_HDR10),
        ShotCount = Get(DolbyVisionField.ShotCount)
      };
    }

    private string Get(NativeMethods.Video parameter) =>
      info.Get(StreamKind.Video, streamPosition, (int)parameter, InfoKind.Text) ?? string.Empty;

    // The library 26.12 answers nothing when a Dolby Vision field is asked for by name, so the fields the media added to
    // the stream, which follow those of the library's table, are read by their number.
    private Dictionary<string, string> ReadDolbyVisionFields()
    {
      var fields = new Dictionary<string, string>(StringComparer.Ordinal);
      var count = info.CountGet(StreamKind.Video, streamPosition);
      for (var index = Enum.GetValues(typeof(NativeMethods.Video)).Length; index < count; index++)
      {
        var name = info.Get(StreamKind.Video, streamPosition, index, InfoKind.Name);
        if (name is not null && name.StartsWith("DolbyVision", StringComparison.Ordinal))
        {
          fields[name] = info.Get(StreamKind.Video, streamPosition, index, InfoKind.Text) ?? string.Empty;
        }
      }

      return fields;
    }
  }
}
