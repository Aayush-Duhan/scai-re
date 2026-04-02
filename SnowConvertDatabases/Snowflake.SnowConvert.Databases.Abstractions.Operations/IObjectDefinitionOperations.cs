using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions.Models;

namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface IObjectDefinitionOperations : IOperationsContext
{
	Task<ObjectDefinitionInternalResult> GetObjectDefinitionAsync(ObjectSelector objectSelector);

	bool SupportsObjectType(TopLevelObjectType objectType);
}
