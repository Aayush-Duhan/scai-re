using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.Infrastructure;

public interface ICompatibilityHelper
{
	Task<Dictionary<string, string>> GetFunctionReplacementsAsync();
}
