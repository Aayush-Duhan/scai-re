using System;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Operations;

namespace Snowflake.SnowConvert.Databases.Factory;

public class DatabaseOperationsFactory(IServiceProvider serviceProvider) : IDatabaseOperationsFactory
{
	public ISourceDatabaseOperations CreateSourceOperations(DbType dbType, string connectionString, CancellationToken cancellationToken)
	{
		ISourceDatabaseOperations requiredKeyedService = serviceProvider.GetRequiredKeyedService<ISourceDatabaseOperations>(dbType);
		requiredKeyedService.InitializeContext(connectionString, cancellationToken);
		return requiredKeyedService;
	}

	public ITargetDatabaseOperations CreateTargetOperations(string connectionString, CancellationToken cancellationToken)
	{
		ITargetDatabaseOperations requiredKeyedService = serviceProvider.GetRequiredKeyedService<ITargetDatabaseOperations>(DbType.Snowflake);
		requiredKeyedService.InitializeContext(connectionString, cancellationToken);
		return requiredKeyedService;
	}
}
