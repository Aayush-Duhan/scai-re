using System;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.Data.Client;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Core.Operations;
using Snowflake.SnowConvert.Databases.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Databases.Snowflake.Operations;

public class SnowflakeDatabaseOperations : OperationsContext, ITargetDatabaseOperations, IDatabaseOperations, IOperationsContext
{
	public global::Snowflake.SnowConvert.Databases.Abstractions.DbType DatabaseType => global::Snowflake.SnowConvert.Databases.Abstractions.DbType.Snowflake;

	public IDeploymentOperations Deployment => _003Cdeployment_003EP;

	public ICloudDataMigrationOperations CloudDataMigration => _003CcloudDataMigration_003EP;

	public SnowflakeDatabaseOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, IDeploymentOperations deployment, ICloudDataMigrationOperations cloudDataMigration)
	{
		_003CexecutorProvider_003EP = executorProvider;
		_003Cdeployment_003EP = deployment;
		_003CcloudDataMigration_003EP = cloudDataMigration;
		base._002Ector();
	}

	public async Task<MaybeError<string>> TestConnectionAsync(CancellationToken ct = default(CancellationToken))
	{
		try
		{
			DbConnection dbConnection = await _003CexecutorProvider_003EP.GetOrCreateConnector(GetConnectionString(), new DbExecutionConfiguration()).OpenConnectionAsync();
			if (dbConnection.State != ConnectionState.Open)
			{
				return MaybeError<string>.Failure($"Invalid connection state {dbConnection.State}");
			}
			return MaybeError<string>.NoError();
		}
		catch (Exception ex)
		{
			SnowflakeDbException innermostSnowflakeDbException = ExceptionUtils.GetInnermostSnowflakeDbException(ex);
			string text = ((innermostSnowflakeDbException != null) ? $"{innermostSnowflakeDbException.Message} (Snowflake Error Code: {innermostSnowflakeDbException.ErrorCode}, SQL State: {innermostSnowflakeDbException.SqlState})" : ExceptionUtils.GetInnermostExceptionMessage(ex));
			return MaybeError<string>.Failure("An error occurred while testing the database connection: " + text);
		}
	}

	public override void InitializeContext(string connectionString, CancellationToken cancellationToken = default(CancellationToken))
	{
		base.InitializeContext(connectionString, cancellationToken);
		Deployment.InitializeContext(connectionString, cancellationToken);
		CloudDataMigration.InitializeContext(connectionString, cancellationToken);
	}
}
