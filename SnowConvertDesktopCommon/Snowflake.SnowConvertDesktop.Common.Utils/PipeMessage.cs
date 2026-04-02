namespace Snowflake.SnowConvertDesktop.Common.Utils;

public static class PipeMessage
{
	public static class CodeProcessor
	{
		public const string GetName = "getName";

		public const string RequiresLicense = "requiresLicense";

		public const string MustValidateScope = "mustValidateScope";

		public const string IsAssessmentAutomaticallyUploaded = "isAssessmentAutomaticallyUploaded";

		public const string GetCodeDescriptor = "getCodeDescriptor";

		public const string ValidateParameters = "validateParameters";

		public const string GetSupportedExtensions = "supportedExtensions";

		public const string Execute = "execute";

		public const string ValidateScope = "validateScope";

		public const string Cancel = "cancel";

		public const string SetLogger = "setLogger";

		public const string ReadProgressDescriptor = "readProgressDescriptor";

		public const string ReadScopeValidationProgressDescriptor = "readScopeValidationProgressDescriptor";
	}

	public static class CodeProcessorResponse
	{
		public const string GetName = "getNameResponse";

		public const string RequiresLicense = "requiresLicenseResponse";

		public const string IsAssessmentAutomaticallyUploaded = "isAssessmentAutomaticallyUploadedResponse";

		public const string MustValidateScope = "mustValidateScopeResponse";

		public const string GetCodeDescriptor = "getCodeDescriptorResponse";

		public const string ValidateParameters = "validateParametersResponse";

		public const string GetSupportedExtensions = "supportedExtensionsResponse";

		public const string ProgressDescriptorUpdate = "progressDescriptorUpdate";

		public const string ScopeValidationProgressDescriptorUpdate = "scopeValidationProgressDescriptorUpdate";

		public const string Execute = "executeResponse";

		public const string ValidateScope = "validateScopeResponse";

		public const string Cancel = "cancelResponse";

		public const string Ok = "ok";

		public const string FinishWritingToOriginalLog = "finishWritingToOriginalLog";

		public const string ProgressDescriptorResponse = "progressDescriptorResponse";

		public const string ScopeValidationProgressDescriptorResponse = "scopeValidationProgressDescriptorResponse";
	}
}
