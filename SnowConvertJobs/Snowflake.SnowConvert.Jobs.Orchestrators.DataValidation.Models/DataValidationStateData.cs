using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.DataValidation.Models;

public class DataValidationStateData : ICloneable<DataValidationStateData>
{
	public string? CurrentTable { get; set; }

	public int StartedTables { get; set; }

	public int TotalTables { get; set; }

	public string? ErrorMessage { get; set; }

	public DataValidationStateData Clone()
	{
		return new DataValidationStateData
		{
			CurrentTable = CurrentTable,
			StartedTables = StartedTables,
			TotalTables = TotalTables,
			ErrorMessage = ErrorMessage
		};
	}
}
