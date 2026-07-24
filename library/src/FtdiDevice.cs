using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace CeetemSoft.Ftd2xx;

/// <summary>
/// Provides a means to access and control an ftdi device connected to the system that utilizes the
/// d2xx driver
/// </summary>
public sealed class FtdiDevice
{
	/// <summary>
	/// Gets the default number of data bits used for a symbol
	/// </summary>
	public const int DefaultDataBits = 8;

	/// <summary>
	/// Gets the default number of stop bits used for a symbol
	/// </summary>
	public const int DefaultStopBits = 1;

	/// <summary>
	/// Gets the default baud rate of the device in bits per second
	/// </summary>
	public const int DefaultBaudRate = 9600;

	/// <summary>
	/// Gets the default read timeout in milliseconds
	/// </summary>
	public const int DefaultReadTimeout = 5000;

	/// <summary>
	/// Gets the default write timeout in milliseconds
	/// </summary>
	public const int DefaultWriteTimeout = 2000;

	private readonly int _index;

	private long _handle;

	private FtdiDevice(int index, short vendorId, short productId, string product, string serial)
	{
		VendorId  = vendorId;
		ProductId = productId;
		Product   = product;
		Serial    = serial;
		_index    = index;
	}

	/// <summary>
	/// Opens the device
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// Thrown if the device is already open
	/// </exception>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem opening the device
	/// </exception>
	public void Open()
	{
		if (IsOpen)
		{
			ThrowDeviceOpen();
		}

		// Open the device
		AssertStatus(FtdiNative.FT_Open(_index, out _handle));

		// Ensure the bit mode is reset
		SetBitMode();
	}

	/// <summary>
	/// Closes the device
	/// </summary>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem closing the device
	/// </exception>
	public void Close()
	{
		if (!IsOpen)
		{
			return;
		}

		// Close the device
		AssertStatus(FtdiNative.FT_Close(_handle));

		// Clear the handle
		_handle = 0;
	}

	/// <summary>
	/// Reads data from the device
	/// </summary>
	/// <param name="data">
	/// The buffer to read the data into
	/// </param>
	/// <returns>
	/// The number of bytes read from the device
	/// </returns>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem reading from the device
	/// </exception>
	public int Read(Span<byte> data)
	{
		AssertStatus(FtdiNative.FT_Read(_handle,
			in MemoryMarshal.GetReference(data), data.Length, out int read));

		return read;
	}

	/// <summary>
	/// Writes data to the device
	/// </summary>
	/// <param name="data">
	/// The data to write to the device
	/// </param>
	/// <returns>
	/// The number of bytes written to the device
	/// </returns>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem writing the data to the device
	/// </exception>
	public int Write(ReadOnlySpan<byte> data)
	{
		AssertStatus(FtdiNative.FT_Write(_handle,
			in MemoryMarshal.GetReference(data), data.Length, out int written));

		return written;
	}

	/// <summary>
	/// Sets the read and write timeouts of the device
	/// </summary>
	/// <param name="readTimeout">
	/// The read timeout in milliseconds
	/// </param>
	/// <param name="writeTimeout">
	/// The write timeout in milliseconds
	/// </param>
	public void SetTimeouts(int readTimeout = DefaultReadTimeout,
		int writeTimeout = DefaultWriteTimeout)
	{
		AssertStatus(FtdiNative.FT_SetTimeouts(_handle, readTimeout, writeTimeout));
	}

	/// <summary>
	/// Sets the flow control mode of the device
	/// </summary>
	/// <param name="mode">
	/// The flow control mode to set
	/// </param>
	/// <param name="xon">
	/// The xon character used in xon / xoff flow control mode
	/// </param>
	/// <param name="xoff">
	/// The xoff character used in xon / xoff flow control mode
	/// </param>
	public void SetFlowControl(FtdiFlowControl mode = FtdiFlowControl.None,
		byte xon = 0, byte xoff = 0)
	{
		AssertStatus(FtdiNative.FT_SetFlowControl(_handle, (short)mode, xon, xoff));
	}

	/// <summary>
	/// Gets the data characteristics for the device
	/// </summary>
	/// <param name="dataBits">
	/// The number of data bits used for a symbol. Valid values are 7 or 8.
	/// </param>
	/// <param name="stopBits">
	/// The number of stop bits used for a symbol. Valid values are 1 or 2.
	/// </param>
	/// <param name="parity">
	/// The parity used for a symbol
	/// </param>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem setting the data characteristics of the device
	/// </exception>
	public void SetDataCharacteristics(int dataBits = DefaultDataBits,
		int stopBits = DefaultStopBits, FtdiParity parity = FtdiParity.None)
	{
		stopBits = stopBits == 1 ? 0 : stopBits;

		AssertStatus(FtdiNative.FT_SetDataCharacteristics(_handle,
			(byte)dataBits, (byte)stopBits, (byte)parity));
	}

	/// <summary>
	/// Sets the baud rate of the device
	/// </summary>
	/// <param name="baud">
	/// The baud rate in bits per second
	/// </param>
	public void SetBaudRate(int baud = DefaultBaudRate)
		=> AssertStatus(FtdiNative.FT_SetBaudRate(_handle, baud));

	/// <summary>
	/// Asserts or de asserts a break condition on the uart transmit pin of the device
	/// </summary>
	/// <param name="assert">
	/// True to assert a break condition, false to de assert any break condition
	/// </param>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem writing the break condition of the device
	/// </exception>
	public void WriteBreak(bool assert = false)
	{
		if (assert)
		{
			AssertStatus(FtdiNative.FT_SetBreakOn(_handle));
		}
		else
		{
			AssertStatus(FtdiNative.FT_SetBreakOff(_handle));
		}
	}

	/// <summary>
	/// Asserts a break condition on the uart transmit pin of the device
	/// </summary>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem asserting a break condition on the device
	/// </exception>
	public void SetBreak() => WriteBreak(true);

	/// <summary>
	/// De asserts any break condition on the uart transmit pin of the device
	/// </summary>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem de asserting the break condition on the device
	/// </exception>
	public void ClearBreak() => WriteBreak(false);

	/// <summary>
	/// Sets the bit mode of the device
	/// </summary>
	/// <param name="mode">
	/// The bit mode to set
	/// </param>
	/// <param name="control">
	/// The bit mode control value
	/// </param>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem setting the bit mode of the device
	/// </exception>
	public void SetBitMode(FtdiBitMode mode = FtdiBitMode.Reset, int control = 0)
		=> AssertStatus(FtdiNative.FT_SetBitMode(_handle, (byte)control, (byte)mode));

	/// <summary>
	/// Gets the instaneous value of the bus pins of the device
	/// </summary>
	/// <returns>
	/// The value of the bus pins of the device
	/// </returns>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem getting the value of the bus pins of the device
	/// </exception>
	public int GetBitMode()
	{
		AssertStatus(FtdiNative.FT_GetBitMode(_handle, out byte pinValues));

		return pinValues;
	}

	/// <summary>
	/// Gets all the devices connected to the system that match any pattern
	/// </summary>
	/// <returns>
	/// An array containing all the devices that match the given pattern or an empty array if
	/// there are no matches
	/// </returns>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem querying the connected devices within the system
	/// </exception>
	public static FtdiDevice[] GetDevices() => GetDevices(FtdiDeviceIdPattern.Default);

	/// <summary>
	/// Gets all the devices connected to the system that match a given pattern
	/// </summary>
	/// <param name="pattern">
	/// The pattern to match against
	/// </param>
	/// <returns>
	/// An array containing all the devices that match the given pattern or an empty array if
	/// there are no matches
	/// </returns>
	/// <exception cref="FtdiException">
	/// Thrown if there was a problem querying the connected devices within the system
	/// </exception>
	public static FtdiDevice[] GetDevices(in FtdiDeviceIdPattern pattern)
	{
		AssertStatus(FtdiNative.FT_CreateDeviceInfoList(out int count));

		var devices = new List<FtdiDevice>();

		for (int index = 0; index < count; index++)
		{
			var device = QueryDevice(index, pattern);

			if (device != null)
			{
				devices.Add(device);
			}
		}

		return [..devices];
	}

	[SkipLocalsInit]
	private static FtdiDevice? QueryDevice(int index, in FtdiDeviceIdPattern pattern)
	{
		Span<byte> productBytes = stackalloc byte[64];
		Span<byte> serialBytes  = stackalloc byte[16];

		AssertStatus(FtdiNative.FT_GetDeviceInfoDetail(index,
			out int flags, out int _, out int usbIds, out int _,
			in MemoryMarshal.GetReference(serialBytes),
			in MemoryMarshal.GetReference(productBytes), out long _));

		if ((flags & FtdiNative.DeviceOpenFlag) != 0)
		{
			return null;
		}

		short  vendorId  = (short)(usbIds >> 16);
		short  productId = (short)(usbIds & 0xFFFF);
		string product   = DecodeString(productBytes);
		string serial    = DecodeString(serialBytes);

		if (!pattern.IsMatch(vendorId, productId, product, serial))
		{
			return null;
		}

		return new(index, vendorId, productId, product, serial);
	}

	private static void AssertStatus(FtdiStatus status, FtdiStatus expected = FtdiStatus.Ok)
	{
		if (status != expected)
		{
			ThrowFtdiException(status);
		}
	}

	[DoesNotReturn]
	private static void ThrowFtdiException(FtdiStatus status)
	{
		throw new FtdiException(status);
	}

	private static string DecodeString(ReadOnlySpan<byte> bytes)
		=> Encoding.UTF8.GetString(bytes[..bytes.IndexOf((byte)0)]);

	[DoesNotReturn]
	private static void ThrowDeviceOpen()
	{
		throw new InvalidOperationException("The device is already open.");
	}

	/// <summary>
	/// Gets a value that indicates if the device is open or not
	/// </summary>
	public bool IsOpen => _handle != 0;

	/// <summary>
	/// Gets the usb vendor id of the device
	/// </summary>
	public short VendorId { get; private init; }

	/// <summary>
	/// Gets the usb product id of the device
	/// </summary>
	public short ProductId { get; private init; }

	/// <summary>
	/// Gets the usb product description of the device
	/// </summary>
	public string Product { get; private init; }

	/// <summary>
	/// Gets the usb serial of the device
	/// </summary>
	public string Serial { get; private init; }
}