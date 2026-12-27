#region Copyright (C) 2017-2026 Yaroslav Tatarenko

// Copyright (C) 2017-2026 Yaroslav Tatarenko
// This product uses MediaInfo library, Copyright (c) 2002-2026 MediaArea.net SARL.
// https://mediaarea.net

#endregion

using System;
using Microsoft.Win32.SafeHandles;

namespace MediaInfo;

internal sealed class MediaInfoHandle : SafeHandleZeroOrMinusOneIsInvalid
{
  public MediaInfoHandle()
    : base(true)
  {
  }

  public MediaInfoHandle(IntPtr handle)
    : this() => SetHandle(handle);

  protected override bool ReleaseHandle()
  {
    NativeMethods.MediaInfo_Delete(handle);
    return true;
  }
}

internal sealed class MediaInfoListHandle : SafeHandleZeroOrMinusOneIsInvalid
{
  public MediaInfoListHandle()
    : base(true)
  {
  }

  public MediaInfoListHandle(IntPtr handle)
    : this() => SetHandle(handle);

  protected override bool ReleaseHandle()
  {
    NativeMethods.MediaInfoList_Delete(handle);
    return true;
  }
}
