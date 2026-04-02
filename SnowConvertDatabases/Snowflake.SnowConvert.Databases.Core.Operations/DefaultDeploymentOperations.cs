using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;

namespace Snowflake.SnowConvert.Databases.Core.Operations;

public class DefaultDeploymentOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, ILogger logger) : OperationsContext(), IDeploymentOperations, IOperationsContext
{
	protected readonly ILogger Logger = logger;

	private const string SingleLineComment = "--";

	private const string MultiLineCommentStart = "/*";

	private const string MultiLineCommentEnd = "*/";

	private const string UseDatabase = "USE DATABASE";

	private const char NewLine = '\n';

	public async Task DeployObjectAsync(string objectDefinitions, string? selectedDatabase)
	{
		IDbExecutor orCreateExecutorAsync = executorProvider.GetOrCreateExecutorAsync(GetConnectionString(), new DbExecutionConfiguration(60, enableMultiStatementCount: true));
		GetCancellationToken().ThrowIfCancellationRequested();
		try
		{
			logger.LogInformation("Starting object deployment.");
			if (!string.IsNullOrEmpty(selectedDatabase))
			{
				objectDefinitions = CommentOutUseDatabaseStatement(objectDefinitions);
				string useDatabaseQuery = queryProvider.DeploymentQueries.GetUseDatabaseQuery(selectedDatabase);
				objectDefinitions = $"{useDatabaseQuery};{10}{objectDefinitions}";
			}
			await orCreateExecutorAsync.ExecuteQuery(objectDefinitions);
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Error during deployment of object.");
			throw;
		}
	}

	public static string CommentOutUseDatabaseStatement(string objectDefinition)
	{
		if (string.IsNullOrWhiteSpace(objectDefinition) || !objectDefinition.Contains("USE DATABASE", StringComparison.OrdinalIgnoreCase))
		{
			return objectDefinition;
		}
		string[] array = objectDefinition.Split('\n');
		bool inMultiLineComment = false;
		for (int i = 0; i < array.Length; i++)
		{
			string text = RemoveLeadingComments(array[i], ref inMultiLineComment).TrimStart();
			if (!string.IsNullOrEmpty(text))
			{
				if (text.StartsWith("USE DATABASE", StringComparison.OrdinalIgnoreCase))
				{
					array[i] = "--" + array[i];
				}
				break;
			}
		}
		return string.Join('\n', array);
	}

	private static string RemoveLeadingComments(string line, ref bool inMultiLineComment)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return string.Empty;
		}
		string text = line.TrimStart();
		if (inMultiLineComment)
		{
			int num = text.IndexOf("*/");
			if (num >= 0)
			{
				inMultiLineComment = false;
				return text.Substring(num + "*/".Length).TrimStart();
			}
			return string.Empty;
		}
		if (!text.StartsWith("--") && !text.StartsWith("/*"))
		{
			return text;
		}
		if (text.StartsWith("--"))
		{
			return string.Empty;
		}
		if (text.StartsWith("/*"))
		{
			int num2 = text.IndexOf("*/", "/*".Length);
			if (num2 >= 0)
			{
				return text.Substring(num2 + "*/".Length).TrimStart();
			}
			inMultiLineComment = true;
			return string.Empty;
		}
		return text;
	}
}
