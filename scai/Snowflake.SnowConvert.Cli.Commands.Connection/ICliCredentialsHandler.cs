using System.Threading.Tasks;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

public interface ICliCredentialsHandler<T> where T : CommandSettings
{
	Task<Result> ExecuteInlineAsync(T settings);

	Task<Result> ExecuteInteractiveAsync(T settings);

	DbCredentialsToSave? CreateCredentials(string authMethod);
}
