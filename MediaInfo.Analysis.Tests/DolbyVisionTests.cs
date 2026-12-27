#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using static MediaInfo.Analysis.Tests.Fakes.TestPaths;
using System.Threading.Tasks;
using FluentAssertions;
using MediaInfo.Analysis.Sources;
using MediaInfo.Analysis.Tests.Fakes;
using MediaInfo.Model;
using Xunit;

namespace MediaInfo.Analysis.Tests;

/// <summary>Tests for reading the HDR format details and the Dolby Vision metadata of a video stream.</summary>
public class DolbyVisionTests
{
  private static readonly string Movie = P("/media/dv.mkv");

  private static async Task<VideoStream> AnalyzeAsync(System.Action<FakeMediaProfile> configure)
  {
    var fileSystem = new FakeFileSystem().AddFile(Movie, 4096);
    var factory = new FakeNativeMediaInfoFactory();
    var profile = factory.AddMedia(Movie).WithStreams(StreamKind.Video, 1);
    configure(profile);
    var analyzer = MediaInfoAnalyzerBuilder.Create()
      .UseNativeFactory(factory)
      .UseFileSystem(fileSystem)
      .Configure(options => options.OffloadBlockingCalls = false)
      .Build();

    var result = await analyzer.AnalyzeAsync(new FileMediaSource(Movie));
    return result.VideoStreams[0];
  }

  [Fact]
  public async Task Build_ReadsHdrFormatDetailsAndDolbyVision()
  {
    var video = await AnalyzeAsync(p => p
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format, "Dolby Vision")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format_Version, "1.0")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format_Profile, "dvhe.08")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format_Level, "06")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format_Settings, "BL+RPU")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format_Compatibility, "HDR10")
      .AddExtra(StreamKind.Video, 0, "DolbyVision", "Yes")
      .AddExtra(StreamKind.Video, 0, "DolbyVision TargetDisplays_CM29", "100-nit")
      .AddExtra(StreamKind.Video, 0, "DolbyVision TargetDisplays_CM40", "1000-nit")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_MaxCLL, "1000")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_MaxFALL, "400")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_MasteringDisplay_Luminance, "min: 0.0050 cd/m2, max: 1000 cd/m2")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_ChromaSubsampling_Position, "Type 2")
      .AddExtra(StreamKind.Video, 0, "DolbyVision MaxCLL_Level6", "1")
      .AddExtra(StreamKind.Video, 0, "DolbyVision MaxCLL_Level6/String", "1 cd/m2 / 42 cd/m2")
      .AddExtra(StreamKind.Video, 0, "DolbyVision MaxFALL_Level6", "400")
      .AddExtra(StreamKind.Video, 0, "DolbyVision ShotCount", "120")
      .AddExtra(StreamKind.Video, 0, "DolbyVision MasteringDisplay_Luminance_HDR10", "max: 1000 cd/m2")
      .AddExtra(StreamKind.Video, 0, "DolbyVision Profile", "8.1")
      .AddExtra(StreamKind.Video, 0, "DolbyVision CMVersion", "4.0")
      .AddExtra(StreamKind.Video, 0, "DolbyVision BaseLayer_ColorRange", "Limited")
      .AddExtra(StreamKind.Video, 0, "DolbyVision MasteringDisplay_Luminance", "min: 0.0001 cd/m2, max: 4000 cd/m2"));

    video.Hdr.Should().Be(Hdr.DolbyVision);
    video.HdrInfo.Format.Should().Be(Hdr.DolbyVision);
    video.HdrInfo.Version.Should().Be("1.0");
    video.HdrInfo.Profile.Should().Be("dvhe.08");
    video.HdrInfo.Level.Should().Be("06");
    video.HdrInfo.Settings.Should().Be("BL+RPU");
    video.HdrInfo.Compatibility.Should().Be("HDR10");
    video.HdrInfo.MaxCll.Should().Be("1000");
    video.HdrInfo.MaxFall.Should().Be("400");
    video.HdrInfo.MasteringDisplayLuminance.Should().Be("min: 0.0050 cd/m2, max: 1000 cd/m2");
    video.ChromaSubsamplingPosition.Should().Be("Type 2");
    video.HdrInfo.DolbyVision.Should().NotBeNull();
    video.HdrInfo.DolbyVision!.ShotCount.Should().Be("120");
    video.HdrInfo.DolbyVision.MasteringDisplayLuminanceHdr10.Should().Be("max: 1000 cd/m2");
    video.HdrInfo.DolbyVision.Summary.Should().Be("Yes");
    video.HdrInfo.DolbyVision.TargetDisplays.Should().Be("100-nit / 1000-nit");
    video.HdrInfo.DolbyVision.MaxCllLevel6.Should().Be("1 cd/m2 / 42 cd/m2");
    video.HdrInfo.DolbyVision.MaxFallLevel6.Should().Be("400");
    video.HdrInfo.DolbyVision.Profile.Should().Be("8.1");
    video.HdrInfo.DolbyVision.CmVersion.Should().Be("4.0");
    video.HdrInfo.DolbyVision.BaseLayerColorRange.Should().Be("Limited");
    video.HdrInfo.DolbyVision.MasteringDisplayLuminance.Should().Be("min: 0.0001 cd/m2, max: 4000 cd/m2");
    video.HdrInfo.DolbyVision.EnhancementLayer.Should().BeEmpty();
  }

  [Fact]
  public async Task Build_StreamWithSeveralHdrFormats_IsReportedByTheMostSpecificOne()
  {
    var video = await AnalyzeAsync(p => p
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format, "Dolby Vision / SMPTE ST 2086")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_HDR_Format_Compatibility, "HDR10 / HDR10")
      .SetIndexed(StreamKind.Video, 0, (int)NativeMethods.Video.Video_transfer_characteristics, "PQ"));

    video.Hdr.Should().Be(Hdr.DolbyVision);
    video.HdrInfo.Format.Should().Be(Hdr.DolbyVision);
  }

  [Fact]
  public async Task Build_WithoutDolbyVision_LeavesItNull()
  {
    var video = await AnalyzeAsync(_ => { });

    video.HdrInfo.DolbyVision.Should().BeNull();
    video.HdrInfo.Profile.Should().BeEmpty();
  }

  [Theory]
  [InlineData("Summary", "DolbyVision")]
  [InlineData("Profile", "DolbyVision Profile")]
  [InlineData("MasteringDisplay_Luminance", "DolbyVision MasteringDisplay_Luminance")]
  public void ToParameterName_PrefixesTheLibraryName(string field, string expected) =>
    System.Enum.Parse<DolbyVisionField>(field).ToParameterName().Should().Be(expected);
}
