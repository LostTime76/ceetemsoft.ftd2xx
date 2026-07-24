using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace CeetemSoft.Ftd2xx;

/// <summary>
/// Represents a pattern that can be used to filter and match desired ftdi device connected to the
/// system
/// </summary>
public readonly partial struct FtdiDeviceIdPattern
{
	private const string UsbIdStringFormat = "x4";

	/// <summary>
	/// Gets a pattern that matches any input
	/// </summary>
	public static readonly Regex MatchAllPattern = GetMatchAllPattern();

	/// <summary>
	/// Gets a pattern that matches any device
	/// </summary>
	public static readonly FtdiDeviceIdPattern Default = new();

	/// <summary>
	/// Creates a new default pattern that matches any device
	/// </summary>
	public FtdiDeviceIdPattern() { }

	/// <summary>
	/// Determines if the given usb identifiers match against the pattern
	/// </summary>
	/// <param name="vendorId">
	/// The usb vendor id
	/// </param>
	/// <param name="productId">
	/// The usb product id
	/// </param>
	/// <param name="product">
	/// The usb product description
	/// </param>
	/// <param name="serial">
	/// The usb serial
	/// </param>
	/// <returns>
	/// True if the given usb identifiers match against the pattern, false otherwise. If either
	/// <paramref name="product"/> or <paramref name="serial"/> are null or contain  only
	/// whitespace, the function also returns false.
	/// </returns>
	public bool IsMatch(short vendorId, short productId, string? product, string? serial)
	{
		if (string.IsNullOrWhiteSpace(product) || string.IsNullOrWhiteSpace(serial))
		{
			return false;
		}
		else if (!VendorIdPattern.IsMatch(vendorId.ToString(UsbIdStringFormat)))
		{
			return false;
		}
		else if (!ProductIdPattern.IsMatch(productId.ToString(UsbIdStringFormat)))
		{
			return false;
		}
		else if (!ProductPattern.IsMatch(product))
		{
			return false;
		}

		return SerialPattern.IsMatch(serial);
	}

	[GeneratedRegex(".*")]
	private static partial Regex GetMatchAllPattern();

	/// <summary>
	/// Gets or initializes the pattern used to match the usb vendor id
	/// </summary>
	[AllowNull]
	public Regex VendorIdPattern
	{
		get;
		init => field = value ?? MatchAllPattern;
	} = MatchAllPattern;

	/// <summary>
	/// Gets or initializes the pattern used to match the usb product id
	/// </summary>
	[AllowNull]
	public Regex ProductIdPattern
	{
		get;
		init => field = value ?? MatchAllPattern;
	} = MatchAllPattern;

	/// <summary>
	/// Gets or initializes the pattern used to match the usb product description
	/// </summary>
	[AllowNull]
	public Regex ProductPattern
	{
		get;
		init => field = value ?? MatchAllPattern;
	} = MatchAllPattern;

	/// <summary>
	/// Gets or initializes the pattern used to match the usb serial
	/// </summary>
	[AllowNull]
	public Regex SerialPattern
	{
		get;
		init => field = value ?? MatchAllPattern;
	} = MatchAllPattern;
}