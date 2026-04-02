using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

[ExcludeFromCodeCoverage]
public class AddSqlServerConnectionSettings : CommandSettings
{
	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name for this connection")]
	public string? ConnectionName { get; set; }

	[CommandOption("--auth <AUTH>", false)]
	[Description("Authentication method (windows, standard)")]
	public string? Auth { get; set; }

	[CommandOption("--user <USER>", false)]
	[Description("Username")]
	public string? User { get; set; }

	[CommandOption("--database <DATABASE>", false)]
	[Description("Database name")]
	public string? Database { get; set; }

	[CommandOption("--connection-timeout <CONNECTION_TIMEOUT>", false)]
	[Description("Connection timeout in seconds")]
	public int ConnectionTimeout { get; set; }

	[CommandOption("--server-url <SERVER_URL>", false)]
	[Description("SQL Server URL")]
	public string? ServerUrl { get; set; }

	[CommandOption("--port <PORT>", false)]
	[Description("Port number")]
	public string? Port { get; set; }

	[CommandOption("--password <PASSWORD>", false)]
	[Description("Password")]
	public string? Password { get; set; }

	[CommandOption("--trust-server-certificate <TRUST_SERVER_CERTIFICATE>", false)]
	[Description("Trust server certificate")]
	public bool? TrustServerCertificate { get; set; }

	[CommandOption("--encrypt <ENCRYPT>", false)]
	[Description("Encrypt connection")]
	public bool? Encrypt { get; set; }
}
