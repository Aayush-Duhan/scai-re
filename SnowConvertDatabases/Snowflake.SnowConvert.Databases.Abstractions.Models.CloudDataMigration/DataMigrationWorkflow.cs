using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models.CloudDataMigration;

public class DataMigrationWorkflow
{
	[JsonConverter(typeof(StringEnumConverter))]
	public enum WorkflowStatus
	{
		[EnumMember(Value = "pending")]
		Pending,
		[EnumMember(Value = "running")]
		Running,
		[EnumMember(Value = "finished")]
		Finished
	}

	public string WorkflowName { get; }

	public WorkflowStatus Status { get; }

	public DataMigrationWorkflow(string workflowName, string status)
	{
		WorkflowName = workflowName;
		try
		{
			Status = JsonConvert.DeserializeObject<WorkflowStatus>("\"" + status + "\"");
		}
		catch (JsonException)
		{
			throw new ArgumentException("Invalid data migration workflow status: " + status);
		}
	}
}
