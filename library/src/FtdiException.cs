namespace CeetemSoft.Ftd2xx;

/// <summary>
/// Provides an exception for ftdi device errors
/// </summary>
public class FtdiException : Exception
{
	/// <summary>
	/// Creates a new exception with the given status but no message or inner exception
	/// </summary>
	/// <param name="status">
	/// The device status
	/// </param>
	public FtdiException(FtdiStatus status) : this(null, status, null) { }

	/// <summary>
	/// Creates a new exception with the given message, status, and no inner exception
	/// </summary>
	/// <param name="message">
	/// The exception message
	/// </param>
	/// <param name="status">
	/// The device status
	/// </param>
	public FtdiException(string? message, FtdiStatus status) : this(message, status, null) { }

	/// <summary>
	/// Creates a new exception with the given message, status, and inner exception
	/// </summary>
	/// <param name="message">
	/// The exception message
	/// </param>
	/// <param name="status">
	/// The device status
	/// </param>
	/// <param name="inner">
	/// The inner exception
	/// </param>
	public FtdiException(string? message, FtdiStatus status, Exception? inner) : base(message, inner)
	{
		Status = status;
	}

	/// <summary>
	/// Gets the status associated with the exception
	/// </summary>
	public FtdiStatus Status { get; private init; }
}