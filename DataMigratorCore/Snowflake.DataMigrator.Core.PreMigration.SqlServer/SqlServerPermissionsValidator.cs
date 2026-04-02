using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure.Dtos;

namespace Snowflake.DataMigrator.Core.PreMigration.SqlServer;

public class SqlServerPermissionsValidator : PreMigrationHandler
{
	private readonly IDbExecutor _dbExecutor;

	private readonly ILogger<SqlServerPermissionsValidator> _logger;

	public SqlServerPermissionsValidator([FromKeyedServices("sqlserver")] IDbExecutor dbExecutor, ILogger<SqlServerPermissionsValidator> logger)
		: base("SQL Server Permission Validation")
	{
		_dbExecutor = dbExecutor;
		_logger = logger;
	}

	public override async Task RunAsync()
	{
		try
		{
			List<SqlServerPermissionsDto> source = await GetReadPermissionsAsync();
			if (source.Any((SqlServerPermissionsDto p) => !p.HasPermission))
			{
				string text = "Missing SQL Server permissions: " + string.Join(", ", from p in source
					where !p.HasPermission
					select p.Name);
				_logger.LogWarning(text);
				UpdateStatus(PreMigrationHandlerStatus.Failed, text);
			}
			else
			{
				UpdateStatus(PreMigrationHandlerStatus.Successful);
			}
		}
		catch (Exception exception)
		{
			string text2 = "An exception occurred verifying the SQL Server permissions";
			_logger.LogError(exception, text2);
			UpdateStatus(PreMigrationHandlerStatus.Failed, text2 + ". Check the logs for more details.");
		}
	}

	private async Task<List<SqlServerPermissionsDto>> GetReadPermissionsAsync()
	{
		List<Dictionary<string, object>> source = await _dbExecutor.ExecuteQueryAsync("SELECT\r\n\tHAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'SELECT') AS CAN_READ_DATABASE,\r\n\tHAS_PERMS_BY_NAME('INFORMATION_SCHEMA.COLUMNS', 'OBJECT', 'SELECT') AS CAN_READ_INFORMATION_SCHEMA,\r\n\tHAS_PERMS_BY_NAME('sys.tables', 'OBJECT', 'SELECT') AS CAN_READ_SYS_TABLES,\r\n\tHAS_PERMS_BY_NAME(DB_NAME(), 'DATABASE', 'VIEW DATABASE STATE') AS CAN_VIEW_DATABASE_STATE,\r\n\tHAS_PERMS_BY_NAME('sys.databases', 'OBJECT', 'SELECT') AS CAN_READ_SYS_DATABASES;");
		if (!source.Any())
		{
			return new List<SqlServerPermissionsDto>();
		}
		Dictionary<string, object> dictionary = source.First();
		return new List<SqlServerPermissionsDto>
		{
			new SqlServerPermissionsDto
			{
				Name = "Database Read",
				HasPermission = Convert.ToBoolean(dictionary["CAN_READ_DATABASE"])
			},
			new SqlServerPermissionsDto
			{
				Name = "INFORMATION_SCHEMA Read",
				HasPermission = Convert.ToBoolean(dictionary["CAN_READ_INFORMATION_SCHEMA"])
			},
			new SqlServerPermissionsDto
			{
				Name = "sys.tables Read",
				HasPermission = Convert.ToBoolean(dictionary["CAN_READ_SYS_TABLES"])
			},
			new SqlServerPermissionsDto
			{
				Name = "View Database State",
				HasPermission = Convert.ToBoolean(dictionary["CAN_VIEW_DATABASE_STATE"])
			}
		};
	}
}
