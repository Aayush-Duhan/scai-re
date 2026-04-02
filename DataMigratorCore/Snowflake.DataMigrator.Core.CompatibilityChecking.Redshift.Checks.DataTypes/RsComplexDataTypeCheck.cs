using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Snowflake.DataMigrator.Core.AliasMapping;
using Snowflake.DataMigrator.Core.CompatibilityChecking.Interfaces;
using Snowflake.DataMigrator.Core.DbExecutors;
using Snowflake.DataMigrator.Core.Infrastructure;

namespace Snowflake.DataMigrator.Core.CompatibilityChecking.Redshift.Checks.DataTypes;

public abstract class RsComplexDataTypeCheck : IDataTypeCheck, ICheck
{
	public IDbExecutor DbExecutor { get; }

	public string DatabaseName { get; set; }

	public TableMetadata TableMetadata { get; set; }

	public IList<string> ColumnNames { get; }

	public ILogger Logger => _003Clogger_003EP;

	public abstract string Warning { get; }

	public abstract string TypeName { get; }

	public abstract string Script { get; }

	protected RsComplexDataTypeCheck([FromKeyedServices("redshift")] IDbExecutor dbExecutor, ILogger logger)
	{
		_003Clogger_003EP = logger;
		DbExecutor = dbExecutor;
		DatabaseName = string.Empty;
		ColumnNames = new List<string>();
		base._002Ector();
	}

	public virtual bool ShouldCheck()
	{
		ColumnNames.Clear();
		bool result = false;
		foreach (var item in from col in TableMetadata.Columns
			select (Name: col.Name, SourceType: col.SourceType) into column
			where RedshiftAliasMapping.GetSourceTypeName(column.SourceType).Equals(TypeName, StringComparison.OrdinalIgnoreCase)
			select column)
		{
			ColumnNames.Add(item.Item1);
			result = true;
		}
		return result;
	}

	public virtual async Task<bool> Check()
	{
		foreach (string columnName in ColumnNames)
		{
			string sql = FormatScript(columnName);
			long result = 0L;
			try
			{
				result = await DbExecutor.ExecuteScalarAsync<long>(sql);
			}
			catch (Exception ex)
			{
				_003Clogger_003EP.LogError(ex.Message);
			}
			if (result > 0)
			{
				LogWarning($"{Environment.NewLine}  Offending column: '{TableMetadata.Schema}.{TableMetadata.Name}.{columnName}'.{Environment.NewLine}  {result} row(s) are incompatible with Snowflake.");
				return false;
			}
		}
		return true;
	}

	public void LogWarning(string additionalInfo = "")
	{
		Logger.LogWarning(Warning + " " + additionalInfo);
	}

	protected virtual string FormatScript(string columnName)
	{
		return string.Format(Script, TableMetadata.Schema, TableMetadata.Name, columnName);
	}
}
