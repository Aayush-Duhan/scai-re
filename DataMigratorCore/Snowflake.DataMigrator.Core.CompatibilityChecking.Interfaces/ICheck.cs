using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;

public interface ICheck
{
	string DatabaseName { get; set; }

	TableMetadata TableMetadata { get; set; }

	ILogger Logger { get; }

	string Warning { get; }

	bool ShouldCheck();

	Task<bool> Check();

	void LogWarning(string additionalInfo = "");
}
