#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using System.IO;
using System.Runtime.InteropServices;

#pragma warning disable 1591 // Disable XML documentation warnings

namespace MediaInfo
{
  /// <summary>
  /// Describes options to open file in MediaInfoList
  /// </summary>
  [Flags]
  public enum InfoFileOptions
  {
    /// <summary>
    /// Default value, no options
    /// </summary>
    Nothing = 0x00,

    /// <summary>
    /// Do not process directories recursively
    /// </summary>
    NoRecursive = 0x01,

    /// <summary>
    /// Close all files
    /// </summary>
    CloseAll = 0x02,

    /// <summary>
    /// Maximum value, used for validation
    /// </summary>
    Max = 0x04
  };

  /// <summary>
  /// Describes stream kinds
  /// </summary>
  public enum StreamKind
  {
    /// <summary>
    /// The general (container, disk info)
    /// </summary>
    General,

    /// <summary>
    /// The video stream
    /// </summary>
    Video,

    /// <summary>
    /// The audio stream
    /// </summary>
    Audio,

    /// <summary>
    /// The subtitles and text stream
    /// </summary>
    Text,

    /// <summary>
    /// The other (chapters) stream kind
    /// </summary>
    Other,

    /// <summary>
    /// The image stream
    /// </summary>
    Image,

    /// <summary>
    /// The menu stream
    /// </summary>
    Menu,
  }

  /// <summary>
  /// Describes kinds of information
  /// </summary>
  public enum InfoKind
  {
    /// <summary>
    /// The name of the parameter
    /// </summary>
    Name,

    /// <summary>
    /// The text value of the parameter
    /// </summary>
    Text,

    /// <summary>
    /// The measure of the parameter
    /// </summary>
    Measure,

    /// <summary>
    /// The options of the parameter
    /// </summary>
    Options,

    /// <summary>
    /// The text of the name of the parameter
    /// </summary>
    NameText,

    /// <summary>
    /// The text of the measure of the parameter
    /// </summary>
    MeasureText,

    /// <summary>
    /// The information of the parameter
    /// </summary>
    Info,

    /// <summary>
    /// The how to of the parameter
    /// </summary>
    HowTo
  }

  /// <summary>
  /// Describes the ISO 21496-1 gain map parameters reported by the library as <c>GainMap_*</c>.
  /// </summary>
  internal enum GainMapField
  {
    /// <summary>HDR headroom of the base image (<c>GainMap_BaseHeadroom</c>).</summary>
    BaseHeadroom,

    /// <summary>HDR headroom of the alternate image (<c>GainMap_AlternateHeadroom</c>).</summary>
    AlternateHeadroom,

    /// <summary>Minimum gain map value (<c>GainMap_Min</c>).</summary>
    Min,

    /// <summary>Maximum gain map value (<c>GainMap_Max</c>).</summary>
    Max,

    /// <summary>Gain map gamma (<c>GainMap_Gamma</c>).</summary>
    Gamma,

    /// <summary>Offset of the base image (<c>GainMap_BaseOffset</c>).</summary>
    BaseOffset,

    /// <summary>Offset of the alternate image (<c>GainMap_AlternateOffset</c>).</summary>
    AlternateOffset,

    /// <summary>Whether the base color space is used (<c>GainMap_UseBaseColorSpace</c>).</summary>
    UseBaseColorSpace
  }

  /// <summary>
  /// Provides the library parameter names of <see cref="GainMapField"/> values.
  /// </summary>
  internal static class GainMapFieldExtensions
  {
    /// <summary>
    /// Gets the library parameter name of the gain map field.
    /// </summary>
    /// <param name="field">The gain map field.</param>
    /// <returns>Returns the <c>GainMap_*</c> parameter name.</returns>
    public static string ToParameterName(this GainMapField field) => "GainMap_" + field;
  }

  /// <summary>
  /// Describes the Dolby Vision parameters reported by the library as <c>DolbyVision &lt;Name&gt;</c>.
  /// </summary>
  /// <remarks>The member names match the parameter names after the <c>DolbyVision </c> prefix.</remarks>
  internal enum DolbyVisionField
  {
    /// <summary>Summary, reported as <c>DolbyVision</c> without a suffix.</summary>
    Summary,

    /// <summary>Profile (<c>DolbyVision Profile</c>).</summary>
    Profile,

    /// <summary>Enhancement layer type (<c>DolbyVision EnhancementLayer</c>).</summary>
    EnhancementLayer,

    /// <summary>Bit depth (<c>DolbyVision BitDepth</c>).</summary>
    BitDepth,

    /// <summary>Base layer color range (<c>DolbyVision BaseLayer_ColorRange</c>).</summary>
    BaseLayer_ColorRange,

    /// <summary>Content mapping version (<c>DolbyVision CMVersion</c>).</summary>
    CMVersion,

    /// <summary>Display management version (<c>DolbyVision DMVersion</c>).</summary>
    DMVersion,

    /// <summary>Mastering display name (<c>DolbyVision MasteringDisplay_Name</c>).</summary>
    MasteringDisplay_Name,

    /// <summary>Mastering display identifier (<c>DolbyVision MasteringDisplay_ID</c>).</summary>
    MasteringDisplay_ID,

    /// <summary>Mastering display color primaries (<c>DolbyVision MasteringDisplay_ColorPrimaries</c>).</summary>
    MasteringDisplay_ColorPrimaries,

    /// <summary>Mastering display luminance (<c>DolbyVision MasteringDisplay_Luminance</c>).</summary>
    MasteringDisplay_Luminance,

    /// <summary>Mastering display luminance as signalled for HDR10 (<c>DolbyVision MasteringDisplay_Luminance_HDR10</c>).</summary>
    MasteringDisplay_Luminance_HDR10,

    /// <summary>Mastering display diagonal (<c>DolbyVision MasteringDisplay_Diagonal</c>).</summary>
    MasteringDisplay_Diagonal,

    /// <summary>Target displays (<c>DolbyVision TargetDisplays</c>).</summary>
    TargetDisplays,

    /// <summary>Target displays of content mapping 2.9 (<c>DolbyVision TargetDisplays_CM29</c>).</summary>
    TargetDisplays_CM29,

    /// <summary>Target displays of content mapping 4.0 (<c>DolbyVision TargetDisplays_CM40</c>).</summary>
    TargetDisplays_CM40,

    /// <summary>MaxCLL of the level 6 metadata (<c>DolbyVision MaxCLL_Level6</c>).</summary>
    MaxCLL_Level6,

    /// <summary>MaxFALL of the level 6 metadata (<c>DolbyVision MaxFALL_Level6</c>).</summary>
    MaxFALL_Level6,

    /// <summary>Active area (<c>DolbyVision ActiveArea</c>).</summary>
    ActiveArea,

    /// <summary>Active area display aspect ratio (<c>DolbyVision Active_DisplayAspectRatio</c>).</summary>
    Active_DisplayAspectRatio,

    /// <summary>Content type (<c>DolbyVision Content_Type</c>).</summary>
    Content_Type,

    /// <summary>White point (<c>DolbyVision WhitePoint</c>).</summary>
    WhitePoint,

    /// <summary>Reference mode (<c>DolbyVision ReferenceMode</c>).</summary>
    ReferenceMode,

    /// <summary>Number of shots (<c>DolbyVision ShotCount</c>).</summary>
    ShotCount
  }

  /// <summary>
  /// Provides the library parameter names of <see cref="DolbyVisionField"/> values.
  /// </summary>
  internal static class DolbyVisionFieldExtensions
  {
    /// <summary>
    /// Gets the library parameter name of the Dolby Vision field.
    /// </summary>
    /// <param name="field">The Dolby Vision field.</param>
    /// <returns>Returns the <c>DolbyVision</c> parameter name.</returns>
    public static string ToParameterName(this DolbyVisionField field) =>
      field == DolbyVisionField.Summary ? "DolbyVision" : "DolbyVision " + field;
  }

  /// <summary>
  /// Describes the IPTC fields the library reports by name in the general stream, from IPTC-IIM and from XMP.
  /// </summary>
  /// <remarks>The member names match the parameter names, except that <c>_String</c> stands for <c>/String</c>.</remarks>
  internal enum IptcField
  {
    /// <summary><c>Headline</c>.</summary>
    Headline,

    /// <summary><c>Credit</c>.</summary>
    Credit,

    /// <summary><c>Source</c>.</summary>
    Source,

    /// <summary><c>CreatorJobTitle</c>.</summary>
    CreatorJobTitle,

    /// <summary><c>DescriptionWriter</c>.</summary>
    DescriptionWriter,

    /// <summary><c>Contact</c>.</summary>
    Contact,

    /// <summary><c>Instructions</c>.</summary>
    Instructions,

    /// <summary><c>JobId</c>.</summary>
    JobId,

    /// <summary><c>Urgency</c>.</summary>
    Urgency,

    /// <summary><c>Category</c>.</summary>
    Category,

    /// <summary><c>SupplementalCategories</c>.</summary>
    SupplementalCategories,

    /// <summary><c>IntellectualGenre</c>.</summary>
    IntellectualGenre,

    /// <summary><c>SubjectCode</c>.</summary>
    SubjectCode,

    /// <summary><c>SceneCode</c>.</summary>
    SceneCode,

    /// <summary><c>SubjectReference</c>.</summary>
    SubjectReference,

    /// <summary><c>ObjectAttributeReference</c>.</summary>
    ObjectAttributeReference,

    /// <summary><c>EditStatus</c>.</summary>
    EditStatus,

    /// <summary><c>FixtureIdentifier</c>.</summary>
    FixtureIdentifier,

    /// <summary><c>ObjectCycle</c>.</summary>
    ObjectCycle,

    /// <summary><c>City</c>.</summary>
    City,

    /// <summary><c>Sublocation</c>.</summary>
    Sublocation,

    /// <summary><c>State</c>.</summary>
    State,

    /// <summary><c>CountryCode</c>.</summary>
    CountryCode,

    /// <summary><c>ContentLocationCode</c>.</summary>
    ContentLocationCode,

    /// <summary><c>ContentLocationName</c>.</summary>
    ContentLocationName,

    /// <summary><c>ExpirationDate</c>.</summary>
    ExpirationDate,

    /// <summary><c>DigitalSourceType</c>.</summary>
    DigitalSourceType,

    /// <summary><c>DigitalSourceType/String</c>.</summary>
    DigitalSourceType_String
  }

  /// <summary>
  /// Provides the library parameter names of <see cref="IptcField"/> values.
  /// </summary>
  internal static class IptcFieldExtensions
  {
    /// <summary>
    /// Gets the library parameter name of the IPTC field.
    /// </summary>
    /// <param name="field">The IPTC field.</param>
    /// <returns>Returns the parameter name.</returns>
    public static string ToParameterName(this IptcField field) =>
      field.ToString().Replace('_', '/');
  }

  /// <summary>
  /// Describes kinds of information to search in MediaInfoList
  /// </summary>
  public enum InfoOptions
  {
    /// <summary>
    /// The name of the parameter
    /// </summary>
    ShowInInform,

    /// <summary>
    /// The name of the parameter in case it is supported, else empty string
    /// </summary>
    Support,

    /// <summary>
    /// The name of the parameter in case it is supported, else the name of the parameter
    /// </summary>
    ShowInSupported,

    /// <summary>
    /// The value of the parameter in case it is supported, else empty string
    /// </summary>
    TypeOfValue
  }

  /// <summary>
  /// Describes low-level function to access to mediaInfo library
  /// </summary>
  /// <remarks>
  /// All functions in this class will return empty string if library is not loaded successfully. So, you can check if library is loaded by checking if Inform() method returns empty string or not.
  /// </remarks>
  /// <seealso cref="IDisposable" />
  public class MediaInfo : IMediaInfoReader, ILibraryCompatibilityProvider, IDisposable
  {
#if NETFRAMEWORK
    private const string MediaInfoFileName = "MediaInfo.dll";
    private const string LibCurlFileName = "libcurl.dll";
    private const string LibCryptoFileName = "libcrypto-4.dll";
    private const string LibSslFileName = "libssl-4.dll";
    private const string LibCryptoFileName64Bit = "libcrypto-4-x64.dll";
    private const string LibSslFileName64Bit = "libssl-4-x64.dll";
    private const string LibCryptoFileNameArm64 = "libcrypto-4-arm64.dll";
    private const string LibSslFileNameArm64 = "libssl-4-arm64.dll";
    private const string LibSshFileName = "libssh2.dll";
    private const string BrotliCommonFileName = "brotlicommon.dll";
    private const string BrotliDecFileName = "brotlidec.dll";
    private const string BrotliEncFileName = "brotlienc.dll";
#else
    private const string MediaInfoFileName = "libmediainfo";
    private const string LibCurlFileName = "libcurl";
    private const string BrotliCommonFileName = "brotlicommon";
    private const string BrotliDecFileName = "brotlidec";
    private const string BrotliEncFileName = "brotlienc";
    private const string LibSshFileName = "libssh2";
    private const string LibCryptoFileName = "libcrypto";
    private const string LibSslFileName = "libssl";
#endif

    private readonly bool _mustUseAnsi;

    // How many times a library has been asked to load. For the tests.
    internal static int LibraryLoads;

    /// <summary>
    /// Initializes a new instance of the <see cref="MediaInfo"/> class.
    /// </summary>
#if NETFRAMEWORK
    public MediaInfo() :
      this(Environment.Is64BitProcess ?
#if NET481_OR_GREATER
          RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? @".\ARM64" : @".\x64" :
#else
          @".\x64" :
#endif
          @".\x86")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MediaInfo"/> class.
    /// </summary>
    /// <param name="pathToDll">The path to the directory containing the MediaInfo library.</param>
    public MediaInfo(string pathToDll)
    {
      _mustUseAnsi = Environment.OSVersion.ToString().IndexOf("Windows", StringComparison.OrdinalIgnoreCase) == -1;

      // Every library is loaded by its full path from this one folder. A library that is not found there is not looked
      // for anywhere else, because the first folder that has one would otherwise be trusted with the process.
      var directory = ResolveDirectory(pathToDll);
      LoadModule(directory, BrotliCommonFileName);
      LoadModule(directory, BrotliDecFileName);
      LoadModule(directory, BrotliEncFileName);
      LoadModule(directory, Environment.Is64BitProcess ?
#if NET481_OR_GREATER
        (RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? LibCryptoFileNameArm64 : LibCryptoFileName64Bit) : LibCryptoFileName);
#else
        LibCryptoFileName64Bit : LibCryptoFileName);
#endif
      LoadModule(directory, Environment.Is64BitProcess ?
#if NET481_OR_GREATER
        (RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? LibSslFileNameArm64 : LibSslFileName64Bit) : LibSslFileName);
#else
        LibSslFileName64Bit : LibSslFileName);
#endif
      LoadModule(directory, LibSshFileName);
      LoadModule(directory, LibCurlFileName);
      if (LoadModule(directory, MediaInfoFileName, out var loadError) == IntPtr.Zero)
      {
        // Without the module, importing from it would search the working directory and the path for a library of that
        // name, which is exactly what loading by full path avoids.
        LoadFailure = $"{MediaInfoFileName} could not be loaded from '{directory}' (error {loadError}).";
        return;
      }

      try
      {
        _handle = new MediaInfoHandle(NativeMethods.MediaInfo_New());
      }
      catch (Exception exception)
      {
        LoadFailure = exception.Message;
      }
    }

    // A relative folder is looked for next to this assembly first, because the working directory is not a place the
    // application can vouch for.
    private static string ResolveDirectory(string path)
    {
      if (!Path.IsPathRooted(path))
      {
        var assemblyDirectory = Path.GetDirectoryName(typeof(MediaInfo).Assembly.Location);
        if (!string.IsNullOrEmpty(assemblyDirectory))
        {
          var candidate = Path.Combine(assemblyDirectory, path);
          if (Directory.Exists(candidate))
          {
            return Path.GetFullPath(candidate);
          }
        }
      }

      return Path.GetFullPath(path);
    }

    private static IntPtr LoadModule(string directory, string fileName) =>
      LoadModule(directory, fileName, out _);

    // A module stays loaded for the life of the process, so it is asked for once. A failure is not remembered.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, IntPtr> Modules =
      new(StringComparer.OrdinalIgnoreCase);

    private static IntPtr LoadModule(string directory, string fileName, out int error)
    {
      var path = Path.Combine(directory, fileName);
      if (Modules.TryGetValue(path, out var loaded))
      {
        error = 0;
        return loaded;
      }

      System.Threading.Interlocked.Increment(ref LibraryLoads);
      var module = NativeMethods.LoadLibraryEx(
        path,
        IntPtr.Zero,
        NativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR |
        NativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DEFAULT_DIRS);
      if (module == IntPtr.Zero && Marshal.GetLastWin32Error() == InvalidParameter)
      {
        // Windows that does not know the flags above: the folder of the library is searched first, the working directory
        // is not searched before it.
        module = NativeMethods.LoadLibraryEx(path, IntPtr.Zero, NativeMethods.LoadLibraryFlags.LOAD_WITH_ALTERED_SEARCH_PATH);
      }

      error = module == IntPtr.Zero ? Marshal.GetLastWin32Error() : 0;
      if (module != IntPtr.Zero)
      {
        Modules[path] = module;
      }

      return module;
    }

    private const int InvalidParameter = 87;
#else
    private static readonly Lazy<bool> Dependencies = new(LoadDependencies);

    private static bool LoadDependencies()
    {
#if NET6_0_OR_GREATER
      // .NET 6.0 and later support native library dependencies, so we don't need to load libcurl manually. However, we still need to ensure that libcurl is
      // loaded before MediaInfo library, otherwise MediaInfo library will fail to load due to missing libcurl symbols. This is a workaround for the issue
      // in .NET 6.0 and later, which do not support native library dependencies in the same way as .NET Core 3.1 and .NET 5.0.
      var currentAssembly = typeof(MediaInfo).Assembly;
      System.Threading.Interlocked.Increment(ref LibraryLoads);
      NativeLibrary.TryLoad(LibCurlFileName, currentAssembly, null, out _);
      NativeLibrary.TryLoad(MediaInfoFileName, currentAssembly, null, out _);
#else
#if NETSTANDARD2_1_OR_GREATER
      // Ensure that libcurl is loaded before MediaInfo library, otherwise MediaInfo library will fail to load due to missing libcurl symbols.
      // This is a workaround for the issue in .NET Core 3.1 and .NET 5.0, which do not support native library dependencies in the same way as .NET 6.0 and later.
      CurlNativeMethods.curl_version();
#endif
#endif
      return true;
    }

    public MediaInfo()
    {
      _ = Dependencies.Value;
      try
      {
        _handle = new MediaInfoHandle(NativeMethods.MediaInfo_New());
      }
      catch (Exception exception)
      {
        LoadFailure = exception.Message;
      }

      _mustUseAnsi = false;
    }
#endif
            /// <summary>
            /// Finalizes an instance of the <see cref="MediaInfo"/> class.
            /// </summary>
            ~MediaInfo()
    {
      Dispose(false);
    }

    /// <summary>
    /// Opens the specified file name to access to media stream data.
    /// </summary>
    /// <param name="fileName">The path to the media file.</param>
    /// <returns>Returns internal handle to access to low-level functions.</returns>
    public IntPtr Open(string fileName)
    {
      if (Handle == IntPtr.Zero)
      {
        return IntPtr.Zero;
      }

      return _mustUseAnsi ?
        NativeMethods.MediaInfoA_Open(_handle, fileName) :
        NativeMethods.MediaInfo_Open(_handle, fileName);
    }

    /// <summary>
    /// Gets the library handle to access to low-level functions.
    /// </summary>
    /// <remarks>
    /// This property is used to access to low-level functions, such as Open_Buffer_Init, Open_Buffer_Continue, Open_Buffer_Finalize, etc. If library is not loaded successfully, this property will return IntPtr.Zero.
    /// </remarks>
    public IntPtr Handle => _handle.DangerousGetHandle();

    // Zero until the library has made one, and again after Close. A call keeps it from being released until it returns.
    private MediaInfoHandle _handle = new();

    /// <summary>
    /// Gets the reason the native library could not be loaded, or <see langword="null"/> when it was.
    /// </summary>
    public string? LoadFailure { get; private set; }

    /// <summary>
    /// Opens the buffer initialization to inform library about the file size and offset.
    /// </summary>
    /// <param name="fileSize">Size of the file.</param>
    /// <param name="fileOffset">The file offset.</param>
    /// <returns>Returns internal success code. If library is not loaded successfully, will return IntPtr.Zero.</returns>
    public IntPtr OpenBufferInit(long fileSize, long fileOffset) =>
      Handle == IntPtr.Zero ? IntPtr.Zero : NativeMethods.MediaInfo_Open_Buffer_Init(_handle, fileSize, fileOffset);

    /// <summary>
    /// Opens the buffer continue to inform library about the buffer content.
    /// </summary>
    /// <param name="buffer">The pointer to the buffer.</param>
    /// <param name="bufferSize">Size of the buffer.</param>
    /// <returns>Returns internal success code. If library is not loaded successfully, will return IntPtr.Zero.</returns>
    public IntPtr OpenBufferContinue(IntPtr buffer, IntPtr bufferSize) =>
      Handle == IntPtr.Zero ? IntPtr.Zero : NativeMethods.MediaInfo_Open_Buffer_Continue(_handle, buffer, bufferSize);

    /// <summary>
    /// Opens the buffer continue to inform library about the buffer content by unsafe code.
    /// </summary>
    /// <param name="buffer">The pointer to the buffer.</param>
    /// <param name="bufferSize">Size of the buffer.</param>
    /// <returns>Returns internal success code. If library is not loaded successfully, will return 0.</returns>
    public unsafe int OpenBufferContinue(byte* buffer, int bufferSize) =>
      Handle == IntPtr.Zero ? 0 : (int) NativeMethods.MediaInfo_Open_Buffer_Continue(_handle, buffer, (IntPtr) bufferSize);

    /// <summary>
    /// Opens the buffer to continue to get the position to go to.
    /// </summary>
    /// <returns>Returns the position to go to. If library is not loaded successfully, will return 0.</returns>
    public long OpenBufferContinueGoToGet() =>
      Handle == IntPtr.Zero ? 0 : NativeMethods.MediaInfo_Open_Buffer_Continue_GoTo_Get(_handle);

    /// <summary>
    /// Opens the buffer finalize.
    /// </summary>
    /// <returns>Returns internal success code. If library is not loaded successfully, will return IntPtr.Zero.</returns>
    public IntPtr OpenBufferFinalize() =>
      Handle == IntPtr.Zero ? IntPtr.Zero : NativeMethods.MediaInfo_Open_Buffer_Finalize(_handle);

    /// <summary>
    /// Closes the opened media, leaving the handle available to open another one.
    /// </summary>
    internal void CloseMedia()
    {
      if (Handle != IntPtr.Zero)
      {
        NativeMethods.MediaInfo_Close(_handle);
      }
    }

    /// <summary>
    /// Closes this instance and releases library resources. The instance cannot be used afterwards.
    /// </summary>
    public void Close()
    {
      var released = _handle;
      _handle = new MediaInfoHandle();
      released.Dispose();
    }

    /// <summary>
    /// Informs media stream data in the file. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <returns>
    /// Returns media informs in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Inform()
    {
      if (Handle == IntPtr.Zero)
      {
        return string.Empty;
      }

      return _mustUseAnsi ?
        NativeMethods.MediaInfoA_Inform(_handle, IntPtr.Zero) :
        NativeMethods.MediaInfo_Inform(_handle, IntPtr.Zero);
    }

    /// <summary>
    /// Gets the specified parameter value in the stream by parameter name and kind of information to return. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="kindOfInfo">The kind of information.</param>
    /// <param name="kindOfSearch">The kind of search.</param>
    /// <returns>
    /// Returns the specified parameter value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(StreamKind streamKind, int streamNumber, string parameter, InfoKind kindOfInfo, InfoKind kindOfSearch)
    {
      if (Handle == IntPtr.Zero)
      {
        return string.Empty;
      }

      return _mustUseAnsi ?
        NativeMethods.MediaInfoA_Get(
          _handle,
          (IntPtr)streamKind,
          (IntPtr)streamNumber,
          parameter,
          (IntPtr)kindOfInfo,
          (IntPtr)kindOfSearch) :
        NativeMethods.MediaInfo_Get(
          _handle,
          (IntPtr)streamKind,
          (IntPtr)streamNumber,
          parameter,
          (IntPtr)kindOfInfo,
          (IntPtr)kindOfSearch);
    }

    /// <summary>
    /// Gets the specified parameter value in the stream by parameter index and kind of information to return. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter index.</param>
    /// <param name="kindOfInfo">The kind of information.</param>
     /// <returns>
     /// Returns the specified parameter value in the stream in case library loaded successfully; elsewhere will return empty string.
     /// </returns>
    public string Get(StreamKind streamKind, int streamNumber, int parameter, InfoKind kindOfInfo)
    {
      if (Handle == IntPtr.Zero)
      {
        return string.Empty;
      }

      // The number is that of the field in the enumeration of the wrapper. The library may number the fields differently.
      if (!FieldLayout.Shared.TryGetKnown(streamKind, out var table))
      {
        table = FieldLayout.Shared.GetTable(streamKind, index => GetByNumber(streamKind, streamNumber, index, InfoKind.Name));
      }

      parameter = FieldLayout.Apply(table, parameter);
      return parameter < 0 ? string.Empty : GetByNumber(streamKind, streamNumber, parameter, kindOfInfo);
    }

    private string GetByNumber(StreamKind streamKind, int streamNumber, int parameter, InfoKind kindOfInfo) =>
      _mustUseAnsi ?
        NativeMethods.MediaInfoA_GetI(_handle, (IntPtr)streamKind, (IntPtr)streamNumber, (IntPtr)parameter, (IntPtr)kindOfInfo) :
        NativeMethods.MediaInfo_GetI(_handle, (IntPtr)streamKind, (IntPtr)streamNumber, (IntPtr)parameter, (IntPtr)kindOfInfo);

    /// <summary>
    /// Gets options value by the specified option name and value. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <param name="option">The option name.</param>
    /// <param name="value">The option value.</param>
    /// <returns>
    /// Returns the specified option value in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Option(string option, string value)
    {
      if (Handle == IntPtr.Zero)
      {
        return string.Empty;
      }

      return _mustUseAnsi ?
        NativeMethods.MediaInfoA_Option(_handle, option, value) :
        NativeMethods.MediaInfo_Option(_handle, option, value);
    }

    /// <summary>
    /// Gets current state. If library is not loaded successfully, will return IntPtr.Zero.
    /// </summary>
    /// <returns>
    /// Returns the current state in case library loaded successfully; elsewhere will return IntPtr.Zero.
    /// </returns>
    public IntPtr StateGet() =>
      Handle == IntPtr.Zero ? IntPtr.Zero : NativeMethods.MediaInfo_State_Get(_handle);

    /// <summary>
    /// Gets count of items in stream by stream kind and stream number. If library is not loaded successfully, will return 0.
    /// </summary>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <returns>
    /// Returns the count of items in case library loaded successfully; elsewhere will return 0.
    /// </returns>
    public int CountGet(StreamKind streamKind, int streamNumber) =>
      Handle == IntPtr.Zero ? 0 : (int)NativeMethods.MediaInfo_Count_Get(_handle, (IntPtr)streamKind, (IntPtr)streamNumber);

    /// <summary>
    /// Gets the specified parameter value in the stream by parameter name and kind of information to return. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="kindOfInfo">The kind of information.</param>
    /// <returns>
    /// Returns the specified parameter value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(StreamKind streamKind, int streamNumber, string parameter, InfoKind kindOfInfo) =>
      Get(streamKind, streamNumber, parameter, kindOfInfo, InfoKind.Name);

    /// <summary>
    /// Gets the specified parameter value in the stream by parameter name. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>
    /// Returns the specified parameter value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(StreamKind streamKind, int streamNumber, string parameter) =>
      Get(streamKind, streamNumber, parameter, InfoKind.Text, InfoKind.Name);

    /// <summary>
    /// Gets the specified parameter value in the stream by parameter index. If library is not loaded successfully, will return empty string.
    /// </summary>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>
    /// Returns the specified parameter value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(StreamKind streamKind, int streamNumber, int parameter) =>
      Get(streamKind, streamNumber, parameter, InfoKind.Text);

    /// <summary>
    /// Gets options value by the specified option name.
    /// </summary>
    /// <param name="option">The option.</param>
    /// <returns>
    /// Returns the options value in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Option(string option) =>
      Option(option, string.Empty);

    /// <summary>
    /// Gets count of specified kind of stream in the file. If library is not loaded successfully, will return 0.
    /// </summary>
    /// <param name="streamKind">Kind of the streams.</param>
    /// <returns>
    /// Returns the count of specified kind of streams in case library loaded successfully; elsewhere will return 0.
    /// </returns>
    public int CountGet(StreamKind streamKind) =>
      CountGet(streamKind, -1);

    /// <inheritdoc/>
    string[] ILibraryCompatibilityProvider.GetCompatibilityWarnings() =>
      Handle == IntPtr.Zero ? [] : LibraryCompatibility.Inspect(this);

    /// <inheritdoc/>
    public void Dispose()
    {
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases unmanaged resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
      Close();
    }
  }

  /// <summary>
  /// Describes low-level function to access to mediaInfo lists. If library is not loaded successfully, will return empty string.
  /// </summary>
  /// <seealso cref="IDisposable" />
  public class MediaInfoList : IDisposable
  {
    private readonly bool _useAnsiStrings;
    private MediaInfoListHandle _list;

    /// <summary>
    /// Initializes a new instance of the <see cref="MediaInfoList"/> class.
    /// </summary>
    /// <param name="useAnsiStrings">if set to <c>true</c> will use ANSI strings; otherwise, Unicode strings will be used.</param>
    public MediaInfoList(bool useAnsiStrings)
    {
      _useAnsiStrings = useAnsiStrings;
      _list = new MediaInfoListHandle(NativeMethods.MediaInfoList_New());
    }

    /// <summary>
    /// Finalizes an instance of the <see cref="MediaInfoList"/> class.
    /// </summary>
    ~MediaInfoList()
    {
      Dispose(false);
    }

    /// <summary>
    /// Opens the specified file name to access to media stream data in the list. If library is not loaded successfully, will return -1.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="options">The options.</param>
    /// <returns>
    /// Returns the file position in case library loaded successfully; elsewhere will return -1.
    /// </returns>
    /// <remarks>
    /// The native library honours <paramref name="options"/> from 26.10; 26.05 and earlier ignore them and treat
    /// every call as <see cref="InfoFileOptions.Nothing"/>.
    /// </remarks>
    public int Open(string fileName, InfoFileOptions options) =>
      _useAnsiStrings ?
        (int)NativeMethods.MediaInfoListA_Open(_list, fileName, (IntPtr)options) :
        (int)NativeMethods.MediaInfoList_Open(_list, fileName, (IntPtr)options);

    /// <summary>
    /// Closes the specified file position in the list. If library is not loaded successfully, will do nothing.
    /// </summary>
    /// <param name="filePos">The file position to close. If filePos is -1, all file positions will be closed.</param>
    public void Close(int filePos) =>
      NativeMethods.MediaInfoList_Close(_list, (IntPtr)filePos);

    /// <summary>
    /// Informs the specified file position.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <returns>
    /// Returns the information in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Inform(int filePos) =>
      _useAnsiStrings ?
        NativeMethods.MediaInfoListA_Inform(_list, (IntPtr)filePos, IntPtr.Zero) :
        NativeMethods.MediaInfoList_Inform(_list, (IntPtr)filePos, IntPtr.Zero);

    /// <summary>
    /// Gets the property value in specified file position by stream and property name.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The property name.</param>
    /// <param name="kindOfInfo">The kind of information.</param>
    /// <param name="kindOfSearch">The kind of search.</param>
    /// <returns>
    /// Returns the specified property value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(int filePos, StreamKind streamKind, int streamNumber, string parameter, InfoKind kindOfInfo, InfoKind kindOfSearch) =>
      _useAnsiStrings ?
        NativeMethods.MediaInfoListA_Get(_list, (IntPtr)filePos, (IntPtr)streamKind, (IntPtr)streamNumber, parameter, (IntPtr)kindOfInfo, (IntPtr)kindOfSearch) :
        NativeMethods.MediaInfoList_Get(_list, (IntPtr)filePos, (IntPtr)streamKind, (IntPtr)streamNumber, parameter, (IntPtr)kindOfInfo, (IntPtr)kindOfSearch);

    /// <summary>
    /// Gets the property value in specified file position by stream and property index.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The property index.</param>
    /// <param name="kindOfInfo">The kind of information.</param>
    /// <returns>
    /// Returns the specified property value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(int filePos, StreamKind streamKind, int streamNumber, int parameter, InfoKind kindOfInfo) =>
      _useAnsiStrings ?
        NativeMethods.MediaInfoListA_GetI(_list, (IntPtr)filePos, (IntPtr)streamKind, (IntPtr)streamNumber, (IntPtr)parameter, (IntPtr)kindOfInfo) :
        NativeMethods.MediaInfoList_GetI(_list, (IntPtr)filePos, (IntPtr)streamKind, (IntPtr)streamNumber, (IntPtr)parameter, (IntPtr)kindOfInfo);

    /// <summary>
    /// Sets options value by the specified option name.
    /// </summary>
    /// <param name="option">The option name.</param>
    /// <param name="value">The option value.</param>
    /// <returns>
    /// Returns the specified option value in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Option(string option, string value) =>
      _useAnsiStrings ?
        NativeMethods.MediaInfoListA_Option(_list, option, value) :
        NativeMethods.MediaInfoList_Option(_list, option, value);

    /// <summary>
    /// Gets current state.
    /// </summary>
    /// <returns>
    /// Returns the current state in case library loaded successfully; elsewhere will return IntPtr.Zero.
    /// </returns>
    public int StateGet() =>
      (int)NativeMethods.MediaInfoList_State_Get(_list);

    /// <summary>
    /// Gets count of items in file position and stream.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <returns>
    /// Returns the count of items in the specified file position and stream in case library loaded successfully; elsewhere will return 0.
    /// </returns>
    public int CountGet(int filePos, StreamKind streamKind, int streamNumber) =>
      (int)NativeMethods.MediaInfoList_Count_Get(_list, (IntPtr)filePos, (IntPtr)streamKind, (IntPtr)streamNumber);

    /// <summary>
    /// Opens the specified file name to access to media stream data in the list with default options (InfoFileOptions.Nothing).
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    public void Open(string fileName) =>
      Open(fileName, 0);

    /// <summary>
    /// Closes the specified file position in the list with default value -1, which means all file positions will be closed.
    /// </summary>
    public void Close() =>
      Close(-1);

    /// <summary>
    /// Informs the specified file position with default value 0.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="kindOfInfo">The kind of information.</param>
    /// <returns>
    /// Returns the specified property value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(int filePos, StreamKind streamKind, int streamNumber, string parameter, InfoKind kindOfInfo) =>
      Get(filePos, streamKind, streamNumber, parameter, kindOfInfo, InfoKind.Name);

    /// <summary>
    /// Gets the specified file position.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>
    /// Returns the specified property value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(int filePos, StreamKind streamKind, int streamNumber, string parameter) =>
      Get(filePos, streamKind, streamNumber, parameter, InfoKind.Text, InfoKind.Name);

    /// <summary>
    /// Gets the specified file position.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the stream.</param>
    /// <param name="streamNumber">The stream number.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>
    /// Returns the specified property value in the stream in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Get(int filePos, StreamKind streamKind, int streamNumber, int parameter) =>
      Get(filePos, streamKind, streamNumber, parameter, InfoKind.Text);

    /// <summary>
    /// Gets options value by the specified option name.
    /// </summary>
    /// <param name="option">The option name.</param>
    /// <returns>
    /// Returns the specified option value in case library loaded successfully; elsewhere will return empty string.
    /// </returns>
    public string Option(string option) =>
      Option(option, string.Empty);

    /// <summary>
    /// Gets count of specified kind of stream in th file position.
    /// </summary>
    /// <param name="filePos">The file position.</param>
    /// <param name="streamKind">Kind of the streams.</param>
    /// <returns>
    /// Returns the count of items in the specified file position and stream in case library loaded successfully; elsewhere will return 0.
    /// </returns>
    public int CountGet(int filePos, StreamKind streamKind) =>
      CountGet(filePos, streamKind, -1);

    /// <inheritdoc/>
    public void Dispose()
    {
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases unmanaged resources.
    /// </summary>
    /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
      var released = _list;
      _list = new MediaInfoListHandle();
      released.Dispose();
    }
  }
}