using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Databases.Snowflake.Models;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Constants;

[ExcludeFromCodeCoverage]
public static class SnowflakeAccountConstants
{
	public const string AiVerificationDatabase = "SNOWCONVERT_AI";

	public const string PublicSchema = "PUBLIC";

	public const string DefaultComputePool = "AI_MIGRATOR_COMPUTE_POOL";

	public static readonly ImageIdentifier ServiceImage = new ImageIdentifier(new SnowflakeIdentifier("SNOWCONVERT_AI", "PUBLIC", "IMAGES"), "mssql-server", "latest");

	public static readonly ImageIdentifier JobImage = new ImageIdentifier(new SnowflakeIdentifier("SNOWCONVERT_AI", "PUBLIC", "IMAGES"), "ai-verifier", "3");

	public static readonly SnowflakeIdentifier InputStage = new SnowflakeIdentifier("SNOWCONVERT_AI", "PUBLIC", "MIGRATIONS");

	public static readonly SnowflakeIdentifier OutputStage = new SnowflakeIdentifier("SNOWCONVERT_AI", "PUBLIC", "MIGRATIONS_OUT");

	public const string InputStagePrefix = "input";

	public const string OutputStagePrefix = "output";

	public const string CapabilitiesColumnName = "capabilities";

	public const string AiVerificationsPropertyName = "ai_verifications";

	public const string CortexPrefix = "cortex/";

	public static string GetInputStageDirectoryStage(string JobId, params string[] fragments)
	{
		List<string> list = new List<string>();
		list.Add("ai-verification");
		list.Add(JobId);
		list.Add("input");
		list.AddRange(fragments);
		return FileSystemUtils.CombineStagePath(list.ToArray());
	}

	public static string GetOutputStageDirectoryStage(string JobId, params string[] fragments)
	{
		List<string> list = new List<string>();
		list.Add("ai-verification");
		list.Add(JobId);
		list.Add("output");
		list.AddRange(fragments);
		return FileSystemUtils.CombineStagePath(list.ToArray());
	}
}
