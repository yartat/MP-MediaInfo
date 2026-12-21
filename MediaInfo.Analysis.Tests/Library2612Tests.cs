using FluentAssertions;
using MediaInfo.Builder;
using MediaInfo.Model;
using Xunit;

namespace MediaInfo.Analysis.Tests;

/// <summary>Tests for what changed in the native library 26.12.</summary>
public class Library2612Tests
{
  [Theory]
  [InlineData("MediaInfoLib - v26.12")]
  [InlineData("MediaInfoLib - v26.10")]
  public void CheckVersion_SupportedVersions_ReportNothing(string version) =>
    LibraryCompatibility.CheckVersion(version).Should().BeNull();

  [Theory]
  [InlineData("Dolby Vision 2", Hdr.DolbyVision)]
  [InlineData("Dolby Vision 2 / SMPTE ST 2086", Hdr.DolbyVision)]
  [InlineData("SMPTE ST 2094-50 / SMPTE ST 2086", Hdr.SmpteSt209450)]
  public void TryGetHdr_NewFormats_AreRecognized(string source, Hdr expected)
  {
    source.TryGetHdr(out var result).Should().BeTrue();
    result.Should().Be(expected);
  }

  [Theory]
  [InlineData(1280, 720, "720P")]
  [InlineData(720, 1280, "720P")]
  [InlineData(1080, 1920, "1080P")]
  [InlineData(2160, 3840, "2160P")]
  public void Resolution_DoesNotDependOnOrientation(int width, int height, string expected) =>
    new global::MediaInfo.Model.VideoStream { Width = width, Height = height }.Resolution.Should().Be(expected);

  [Theory]
  [InlineData("clip.mmts", true)]
  [InlineData("clip.tlv", true)]
  [InlineData("photo.jxl", false)]
  public void Extensions_NewFormats_AreKnown(string path, bool video)
  {
    (video ? path.IsVideo() : path.IsPicture()).Should().BeTrue();
  }
}
