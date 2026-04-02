using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Snowflake.AiVerification.Models.Status.Raw;

namespace Snowflake.AiVerification.Models.Status;

[ExcludeFromCodeCoverage]
public class UnitTestExecutionResult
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
