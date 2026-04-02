using System.Collections.Generic;
using Snowflake.DataMigrator.Core.Connectors.ConnectionStringBuilders;

namespace Snowflake.AiVerification.Utils;

public static class SnowflakeConnection
{
	public static string ToStringForLogs(SnowflakeConnectionStringBuilder connectionStringBuilder)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(connectionStringBuilder.Authenticator))
		{
			list.Add("Authenticator: " + connectionStringBuilder.Authenticator);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Host))
		{
			list.Add("Host: " + connectionStringBuilder.Host);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Account))
		{
			list.Add("Account: " + connectionStringBuilder.Account);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.User))
		{
			list.Add("User: " + connectionStringBuilder.User);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Role))
		{
			list.Add("Role: " + connectionStringBuilder.Role);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Warehouse))
		{
			list.Add("Warehouse: " + connectionStringBuilder.Warehouse);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Database))
		{
			list.Add("Database: " + connectionStringBuilder.Database);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Schema))
		{
			list.Add("Schema: " + connectionStringBuilder.Schema);
		}
		if (!string.IsNullOrEmpty(connectionStringBuilder.Scheme))
		{
			list.Add("Scheme: " + connectionStringBuilder.Scheme);
		}
		return string.Join("; ", list);
	}
}
