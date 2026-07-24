namespace CeetemSoft.Ftd2xx;

/// <summary>
/// Represents the set of bit modes supported by an ftdi device
/// </summary>
public enum FtdiBitMode
{
	/// <summary>
	/// No bit mode
	/// </summary>
	Reset = 0,

	/// <summary>
	/// Asynchronous bit bang mode
	/// </summary>
	AsyncBitBang = 1,

	/// <summary>
	/// Mpsse mode
	/// </summary>
	Mpsse = 2,

	/// <summary>
	/// Synchronous bit bang mode
	/// </summary>
	SyncBitBang = 4,

	/// <summary>
	/// Mcu host mode
	/// </summary>
	McuHost = 8,

	/// <summary>
	/// Fast serial mode
	/// </summary>
	FastSerial = 16,

	/// <summary>
	/// Cbus bit bang mode
	/// </summary>
	CbusBitBang = 32,

	/// <summary>
	/// Synchronous fifo mode
	/// </summary>
	SyncFifo = 64
}