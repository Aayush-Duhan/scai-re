using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.AiVerification;

public interface IAiVerificationFileService
{
	Result AcceptFix(AiVerificationCodeUnitStatus codeUnit);

	bool FilesAreIdentical(string path1, string path2);
}
