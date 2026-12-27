#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using System.Collections.Generic;

namespace MediaInfo.Builder
{
  /// <summary>
  /// Builds the fields a media adds to its container, which the library has no fixed place for.
  /// </summary>
  /// <param name="info">The media information source.</param>
  internal class ExtraFieldsBuilder(IMediaInfoReader info)
  {
    /// <summary>
    /// Builds the fields.
    /// </summary>
    /// <returns>Returns the values of the fields by their names. It is empty when the media adds none.</returns>
    public Dictionary<string, string> Build()
    {
      var result = new Dictionary<string, string>(StringComparer.Ordinal);
      var count = info.CountGet(StreamKind.General, 0);

      // The added fields follow those of the library's table and are read by their number. A name that ends with
      // "/String" is the same field formatted for display.
      for (var index = Enum.GetValues(typeof(NativeMethods.General)).Length; index < count; index++)
      {
        var name = info.Get(StreamKind.General, 0, index, InfoKind.Name);
        if (string.IsNullOrEmpty(name) || name.EndsWith("/String", StringComparison.Ordinal))
        {
          continue;
        }

        var value = info.Get(StreamKind.General, 0, index, InfoKind.Text);
        if (!string.IsNullOrEmpty(value))
        {
          result[name] = value;
        }
      }

      return result;
    }
  }
}
