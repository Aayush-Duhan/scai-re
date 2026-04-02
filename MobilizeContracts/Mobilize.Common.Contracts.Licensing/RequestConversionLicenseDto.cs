namespace Mobilize.Common.Contracts.Licensing;

public class RequestConversionLicenseDto
{
	public string FirstName { get; set; } = string.Empty;

	public string LastName { get; set; } = string.Empty;

	public string Mail { get; set; } = string.Empty;

	public string Company { get; set; } = string.Empty;

	public string SourcePlatform { get; set; } = string.Empty;

	public string PartnerCode { get; set; } = string.Empty;

	public string AccessLevel { get; set; } = string.Empty;

	public string Country { get; set; } = string.Empty;

	public string? State { get; set; }

	public bool ReceiveNotifications { get; set; }
}
