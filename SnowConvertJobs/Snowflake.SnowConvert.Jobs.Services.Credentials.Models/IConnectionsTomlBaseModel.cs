using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public interface IConnectionsTomlBaseModel : ITomlModel
{
	TomlTable Connections { get; set; }
}
