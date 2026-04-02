using System;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.Data.Client;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;
using Snowflake.SnowConvert.Databases.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Databases.Snowflake.Operations;

public class SnowflakeSourceDatabaseOperations : DefaultSourceDatabaseOperations
{
	public SnowflakeSourceDatabaseOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, IMetadataOperations metadataOperations, IDataMigrationOperations dataMigrationOperations, IObjectDefinitionOperations objectDefinitionOperations)
	{
		_003CqueryProvider_003EP = queryProvider;
		_003CexecutorProvider_003EP = executorProvider;
		base._002Ector(_003CqueryProvider_003EP, _003CexecutorProvider_003EP, metadataOperations, dataMigrationOperations, objectDefinitionOperations, DbType.Snowflake);
	}

	public override async Task<MaybeError<string>> TestConnectionAsync(CancellationToken ct = default(CancellationToken))
	{
		string testConnectionQuery = _003CqueryProvider_003EP.TestConnectionQuery;
		try
		{
			await _003CexecutorProvider_003EP.GetOrCreateExecutorAsync(GetConnectionString()).ExecuteNonQueryAsync(testConnectionQuery);
			return MaybeError<string>.NoError();
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			string text = ((innermostSnowflakeDbException != null) ? $"{innermostSnowflakeDbException.Message} (Snowflake Error Code: {innermostSnowflakeDbException.ErrorCode}, SQL State: {innermostSnowflakeDbException.SqlState})" : ExceptionUtils.GetInnermostExceptionMessage(ex));
			return MaybeError<string>.Failure("An error occurred while testing the database connection: " + text);
		}
	}
}
