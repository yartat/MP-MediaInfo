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
using Xunit;

namespace MediaInfo.Analysis.Tests;

/// <summary>Tests for reading the number of frames of a stream.</summary>
public class FrameCountTests
{
  private static readonly string Movie = P("/media/frames.mkv");

  [Fact]
  public async Task Analyze_ReadsTheFrameCountAndFallsBackToTheStatisticsOfTheContainer()
  {
    var fileSystem = new FakeFileSystem().AddFile(Movie, 4096);
    var factory = new FakeNativeMediaInfoFactory();
    factory.AddMedia(Movie)
      .WithStreams(StreamKind.Video, 1)
      .WithStreams(StreamKind.Audio, 1)
      .WithStreams(StreamKind.Text, 1)
      .Set(StreamKind.Video, 0, "FrameCount", "432")
      .Set(StreamKind.Audio, 0, "FromStats_FrameCount", "810");
    var analyzer = MediaInfoAnalyzerBuilder.Create().UseNativeFactory(factory).UseFileSystem(fileSystem).Build();

    var result = await analyzer.AnalyzeAsync(new FileMediaSource(Movie));

    result.VideoStreams[0].FrameCount.Should().Be(432);
    result.AudioStreams[0].FrameCount.Should().Be(810);
    result.Subtitles[0].FrameCount.Should().Be(0);
  }
}
