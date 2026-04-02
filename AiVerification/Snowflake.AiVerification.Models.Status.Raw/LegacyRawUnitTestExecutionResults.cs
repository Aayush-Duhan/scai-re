using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace Snowflake.AiVerification.Models.Status.Raw;

[ExcludeFromCodeCoverage]
public class LegacyRawUnitTestExecutionResults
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
