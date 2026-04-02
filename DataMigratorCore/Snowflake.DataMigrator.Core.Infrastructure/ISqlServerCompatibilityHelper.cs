using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public interface ISqlServerCompatibilityHelper : ICompatibilityHelper
{
	Task<int> GetCompatibilityLevelAsync();
}
