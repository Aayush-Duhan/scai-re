using System.Threading.Tasks;

namespace Snowflake.SnowConvert.Databases.Abstractions.Operations;

public interface IDeploymentOperations : IOperationsContext
{
	Task DeployObjectAsync(string objectDefinition, string? selectedDatabase);
}
