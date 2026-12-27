#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using System.Reflection;
using System.Linq;
using System.IO;
using FluentAssertions;
using Xunit;

#pragma warning disable CS0618 // MediaInfoWrapper is obsolete on .NET; it is what these tests are about.

namespace MediaInfo.Wrapper.Tests
{
  public class LegacyWrapperRobustnessTests
  {
    [Fact]
    public void Stream_ThatCannotSeek_DoesNotThrowFromTheConstructor()
    {
      using var stream = new ForwardOnlyStream(new byte[2048]);

      Action create = () => new MediaInfoWrapper(stream);

      create.Should().NotThrow();
    }

    [Theory]
    [InlineData("movie.en.srt", true)]
    [InlineData("movie2.srt", false)]
    public void ExternalSubtitles_OfAnotherFile_AreNotCounted(string subtitle, bool expected)
    {
      var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())).FullName;
      try
      {
        var media = Path.Combine(folder, "movie.mkv");
        File.WriteAllBytes(media, new byte[2048]);
        File.WriteAllText(Path.Combine(folder, subtitle), "1");

        new MediaInfoWrapper(media).HasExternalSubtitles.Should().Be(expected);
      }
      finally
      {
        Directory.Delete(folder, true);
      }
    }

    [Theory]
    [InlineData("http://play.last.fm/x")]
    [InlineData("live5-6.ts")]
    [InlineData("missing-folder/live1-1.ts")]
    public void LiveLocation_WithoutRecordedFiles_DoesNotThrowFromTheConstructor(string location)
    {
      Action create = () => new MediaInfoWrapper(location);

      create.Should().NotThrow();
    }

    [Fact]
    public void ExtraFields_AndRecordedLocation_AreRead()
    {
      // A QuickTime file that holds nothing but user data, as a DJI camera writes it.
      var movie = Atom("moov", Atom("mvhd", new byte[100]).Concat(Atom(
        "udta",
        Text("\u00A9xyz", "+50.9788+11.3277+1.600/").Concat(Text("\u00A9xsp", "-0.10")).ToArray())).ToArray());
      var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".mov");
      File.WriteAllBytes(path, Atom("ftyp", Latin1("qt  \0\0\0\0qt  ")).Concat(movie).ToArray());
      try
      {
        var wrapper = new MediaInfoWrapper(path);

        wrapper.Extra.Should().ContainKey("xsp").WhoseValue.Should().Be("-0.10");
        wrapper.Tags.RecordedLocation.Should().StartWith("50.9788");
      }
      finally
      {
        File.Delete(path);
      }
    }

    private static byte[] Latin1(string value) => System.Text.Encoding.GetEncoding(28591).GetBytes(value);

    private static byte[] Atom(string type, byte[] body)
    {
      var size = body.Length + 8;
      return new[] { (byte)(size >> 24), (byte)(size >> 16), (byte)(size >> 8), (byte)size }
        .Concat(Latin1(type)).Concat(body).ToArray();
    }

    // A text of QuickTime user data: its length, the language, then the text.
    private static byte[] Text(string type, string value) =>
      Atom(type, new byte[] { 0, (byte)value.Length, 0x15, 0xC7 }.Concat(Latin1(value)).ToArray());

    [Fact]
    public void Handle_IsGivenToTheLibraryAsASafeHandle()
    {
      var raw = typeof(MediaInfo).Assembly.GetType("MediaInfo.NativeMethods", true)!
        .GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
        .Where(x => x.Name.StartsWith("MediaInfo", StringComparison.Ordinal))
        .Where(x => x.GetParameters().Any(p => p.Name == "handle" && p.ParameterType == typeof(IntPtr)))
        .Select(x => x.Name)
        .ToArray();

      raw.Should().BeEmpty("a finalizer may free a raw handle while a call that uses it is still running");
    }

    [Fact]
    public void Libraries_AreLoadedOnceForTheProcess()
    {
      using (new MediaInfo())
      {
      }

      var loads = MediaInfo.LibraryLoads;
      using (new MediaInfo())
      {
      }

      MediaInfo.LibraryLoads.Should().Be(loads);
    }

    private sealed class ForwardOnlyStream(byte[] content) : Stream
    {
      private readonly MemoryStream _inner = new(content);

      public override bool CanRead => true;

      public override bool CanSeek => false;

      public override bool CanWrite => false;

      public override long Length => throw new NotSupportedException();

      public override long Position
      {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
      }

      public override void Flush()
      {
      }

      public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);

      public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

      public override void SetLength(long value) => throw new NotSupportedException();

      public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
  }
}
