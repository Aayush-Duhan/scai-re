using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.TermsConditions;

public interface ITermsConditionsService
{
	bool IsAccepted();

	Result RecordAcceptance();

	string GetTermsContent();
}
