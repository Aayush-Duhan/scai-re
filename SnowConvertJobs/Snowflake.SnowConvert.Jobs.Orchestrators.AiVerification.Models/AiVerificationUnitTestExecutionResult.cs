using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models.Raw;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Models;

[ExcludeFromCodeCoverage]
public class AiVerificationUnitTestExecutionResult
{
	[JsonProperty(PropertyName = "dependencies")]
	public RawStatementExecutionResults[]? Dependencies { get; set; }

	[JsonProperty(PropertyName = "objects")]
	public RawStatementExecutionResults[]? Objects { get; set; }

	[JsonProperty(PropertyName = "inserts")]
	public RawStatementExecutionResults[]? Inserts { get; set; }

	[JsonProperty(PropertyName = "calls")]
	public RawStatementExecutionResults[]? Calls { get; set; }
}
