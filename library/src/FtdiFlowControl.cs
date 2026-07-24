namespace CeetemSoft.Ftd2xx;

/// <summary>
/// Represents all the supported flow control modes of an ftdi device
/// </summary>
public enum FtdiFlowControl
{
	/// <summary>
	/// No flow control
	/// </summary>
	None = 0,

	/// <summary>
	/// The rts and cts pins are used for flow control
	/// </summary>
	RtsCts = 0x100,

	/// <summary>
	/// The dtr and dsr pins are used for flow control
	/// </summary>
	DtrDsr = 0x200,

	/// <summary>
	/// Xon / xoff flow control
	/// </summary>
	XonXoff = 0x400
}