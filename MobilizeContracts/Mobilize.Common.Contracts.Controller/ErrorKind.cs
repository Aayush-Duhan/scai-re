namespace Mobilize.Common.Contracts.Controller;

public enum ErrorKind
{
	NoActiveLicense,
	ApplicationLicenseMismatch,
	FailedDownload,
	NoInternetConnection,
	FailedModelReading,
	FailedModelWriting,
	ExpiredLicense,
	LicenseIsNotValidYet,
	InconsistentDates,
	NotEnoughAccumulatedUnits,
	FeatureNotSupported,
	ExecutionModeNotSupported,
	InvalidFingerprint,
	UnexpectedError,
	MaxDownloadsReached,
	LicenseDoesNotExist,
	InvalidParameters,
	InvalidCodeDescriptor,
	UnexpectedSerialNumberOutput
}
