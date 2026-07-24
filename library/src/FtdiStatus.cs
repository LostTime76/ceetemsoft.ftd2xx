namespace CeetemSoft.Ftd2xx;

/// <summary>
/// Represents the set of results returned by the native ftdi functions
/// </summary>
public enum FtdiStatus
{
	/// <summary>
	/// The operation was successful
	/// </summary>
	Ok = 0,

	/// <summary>
	/// The device handle is invalid
	/// </summary>
	InvalidHandle = 1,

	/// <summary>
	/// The device was not found
	/// </summary>
	DeviceNotFound = 2,

	/// <summary>
	/// The device is not open
	/// </summary>
	DeviceNotOpened = 3,

	/// <summary>
	/// There was an io error
	/// </summary>
	IoError = 4,

	/// <summary>
	/// There was a driver resource error
	/// </summary>
	ResourceError = 5,

	/// <summary>
	/// A function parameter is not valid
	/// </summary>
	InvalidParameter = 6,

	/// <summary>
	/// The baud rate setting is not valid
	/// </summary>
	InvalidBaudRate = 7,

	/// <summary>
	/// The device was not opened for erase operations
	/// </summary>
	EraseAccess = 8,

	/// <summary>
	/// The device was not opened for write operations
	/// </summary>
	WriteAccess = 9,

	/// <summary>
	/// There was a problem writing to the device
	/// </summary>
	WriteError = 10,

	/// <summary>
	/// There was a problem reading from the attached eeprom
	/// </summary>
	EepromReadError = 11,

	/// <summary>
	/// There was a problem writing to the attached eeprom
	/// </summary>
	EepromWriteError = 12,

	/// <summary>
	/// There was a problem erasing the attached eeprom
	/// </summary>
	EepromEraseError = 13,

	/// <summary>
	/// There is no eeprom attached to the device
	/// </summary>
	MissingEeprom = 14,

	/// <summary>
	/// The attached eeprom is blank
	/// </summary>
	BlankEeprom = 15,

	/// <summary>
	/// A function argument is not valid
	/// </summary>
	InvalidArgument = 16,

	/// <summary>
	/// The operation is unsupported
	/// </summary>
	Unsupported = 17,

	/// <summary>
	/// Unknown error
	/// </summary>
	Unknown = 18
}