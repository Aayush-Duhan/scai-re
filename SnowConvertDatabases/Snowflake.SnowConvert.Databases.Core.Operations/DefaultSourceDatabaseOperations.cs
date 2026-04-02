using System;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;
using Snowflake.SnowConvert.Databases.Abstractions.Queries;
using Snowflake.SnowConvert.Databases.Utils;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Databases.Core.Operations;

public abstract class DefaultSourceDatabaseOperations : OperationsContext, ISourceDatabaseOperations, IDatabaseOperations, IOperationsContext
{
	public global::Snowflake.SnowConvert.Databases.Abstractions.DbType DatabaseType { get; }

	public IMetadataOperations Metadata => _003CmetadataOperations_003EP;

	public IDataMigrationOperations DataMigration => _003CdataMigrationOperations_003EP;

	public IObjectDefinitionOperations ObjectDefinitions => _003CobjectDefinitionOperations_003EP;

	protected DefaultSourceDatabaseOperations(IQueryProvider queryProvider, IExecutorProvider executorProvider, IMetadataOperations metadataOperations, IDataMigrationOperations dataMigrationOperations, IObjectDefinitionOperations objectDefinitionOperations, global::Snowflake.SnowConvert.Databases.Abstractions.DbType databaseType)
	{
		_003CexecutorProvider_003EP = executorProvider;
		_003CmetadataOperations_003EP = metadataOperations;
		_003CdataMigrationOperations_003EP = dataMigrationOperations;
		_003CobjectDefinitionOperations_003EP = objectDefinitionOperations;
		DatabaseType = databaseType;
		base._002Ector();
	}

	public virtual async Task<MaybeError<string>> TestConnectionAsync(CancellationToken ct = default(CancellationToken))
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
			string innermostExceptionMessage = ExceptionUtils.GetInnermostExceptionMessage(ex);
			return MaybeError<string>.Failure("An error occurred while testing the database connection: " + innermostExceptionMessage);
		}
	}

	public override void InitializeContext(string connectionString, CancellationToken cancellationToken = default(CancellationToken))
	{
		base.InitializeContext(connectionString, cancellationToken);
		Metadata.InitializeContext(connectionString, cancellationToken);
		DataMigration.InitializeContext(connectionString, cancellationToken);
		ObjectDefinitions.InitializeContext(connectionString, cancellationToken);
	}
}
