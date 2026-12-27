#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using static MediaInfo.Analysis.Tests.Fakes.TestPaths;
using System.Threading.Tasks;
using FluentAssertions;
using MediaInfo.Analysis.Results;
using MediaInfo.Analysis.Sources;
using MediaInfo.Analysis.Tests.Fakes;
using Xunit;

namespace MediaInfo.Analysis.Tests;

/// <summary>Tests for reading the fields a media adds to its container and the location it was recorded at.</summary>
public class ExtraFieldTests
{
  private static readonly string Movie = P("/media/dji.mov");

  [Fact]
  public async Task Analyze_ReadsExtraFieldsAndRecordedLocation()
  {
    var fileSystem = new FakeFileSystem().AddFile(Movie, 4096);
    var factory = new FakeNativeMediaInfoFactory();
    factory.AddMedia(Movie)
      .WithStreams(StreamKind.Video, 1)
      .SetIndexed(StreamKind.General, 0, (int)NativeMethods.General.General_Recorded_Location, "50.9788°N 11.3277°E")
      .AddExtra(StreamKind.General, 0, "xsp", "-0.10")
      .AddExtra(StreamKind.General, 0, "gyw", "+17.70")
      .AddExtra(StreamKind.General, 0, "gyw/String", "17.70 degrees")
      .AddExtra(StreamKind.General, 0, "grl", "");
    var analyzer = MediaInfoAnalyzerBuilder.Create().UseNativeFactory(factory).UseFileSystem(fileSystem).Build();

    var result = await analyzer.AnalyzeAsync(new FileMediaSource(Movie));

    result.General.Extra.Should().BeEquivalentTo(
      new System.Collections.Generic.Dictionary<string, string> { ["xsp"] = "-0.10", ["gyw"] = "+17.70" });
    result.General.Tags.RecordedLocation.Should().Be("50.9788°N 11.3277°E");
    result.AsLegacy().Extra.Should().BeEquivalentTo(result.General.Extra);
  }
}
