using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

[ExcludeFromCodeCoverage]
public class AddRedshiftConnectionSettings : CommandSettings
{
	[CommandOption("-c|--connection <CONNECTION>", false)]
	[Description("Name for this connection")]
	public string? ConnectionName { get; set; }

	[CommandOption("--auth <AUTH>", false)]
	[Description("Authentication method (iam-serverless, iam-provisioned-cluster, standard)")]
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

	[CommandOption("--workgroup <WORKGROUP>", false)]
	[Description("Redshift Serverless workgroup name")]
	public string? Workgroup { get; set; }

	[CommandOption("--cluster-id <CLUSTER_ID>", false)]
	[Description("Redshift Provisioned Cluster ID")]
	public string? ClusterId { get; set; }

	[CommandOption("--region <REGION>", false)]
	[Description("AWS region")]
	public string? Region { get; set; }

	[CommandOption("--access-key-id <ACCESS_KEY_ID>", false)]
	[Description("AWS Access Key ID")]
	public string? AccessKeyId { get; set; }

	[CommandOption("--secret-access-key <SECRET_ACCESS_KEY>", false)]
	[Description("AWS Secret Access Key")]
	public string? SecretAccessKey { get; set; }

	[CommandOption("--host <HOST>", false)]
	[Description("Redshift host")]
	public string? Host { get; set; }

	[CommandOption("--port <PORT>", false)]
	[Description("Port number")]
	public string? Port { get; set; }

	[CommandOption("--password <PASSWORD>", false)]
	[Description("Password")]
	public string? Password { get; set; }
}
