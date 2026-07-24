using System.Runtime.InteropServices;

namespace CeetemSoft.Ftd2xx;

internal static partial class FtdiNative
{
	internal const int DeviceOpenFlag = 0x01;

	private const string LibraryName = "ftd2xx";

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_Open(int index, out long handle);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_Close(long handle);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_Read(long handle,
		in byte data, int bytes, out int read);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_Write(long handle,
		in byte data, int bytes, out int written);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetTimeouts(long handle,
		int readTimeout, int writeTimeout);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetFlowControl(long handle,
		short mode, byte xon, byte xoff);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetDataCharacteristics(long handle,
		byte dataBits, byte stopBits, byte parity);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_CreateDeviceInfoList(out int devices);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetBaudRate(long handle, int baud);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetBreakOn(long handle);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetBreakOff(long handle);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_SetBitMode(long handle, byte control, byte mode);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_GetBitMode(long handle, out byte pinValues);

	[LibraryImport(LibraryName)]
	internal static partial FtdiStatus FT_GetDeviceInfoDetail(int index, out int flags,
		out int type, out int usbIds, out int location, in byte serial, in byte product,
		out long handle);
}