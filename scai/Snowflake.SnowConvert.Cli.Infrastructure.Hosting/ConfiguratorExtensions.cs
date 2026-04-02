using System.Diagnostics.CodeAnalysis;
using Snowflake.SnowConvert.Cli.Commands.AiVerification;
using Snowflake.SnowConvert.Cli.Commands.Code;
using Snowflake.SnowConvert.Cli.Commands.Connection;
using Snowflake.SnowConvert.Cli.Commands.Connection.List;
using Snowflake.SnowConvert.Cli.Commands.Connection.SetDefault;
using Snowflake.SnowConvert.Cli.Commands.Connection.Test;
using Snowflake.SnowConvert.Cli.Commands.Data;
using Snowflake.SnowConvert.Cli.Commands.Data.CloudDataMigration;
using Snowflake.SnowConvert.Cli.Commands.Data.LocalDataMigration;
using Snowflake.SnowConvert.Cli.Commands.EtlVerification;
using Snowflake.SnowConvert.Cli.Commands.Git;
using Snowflake.SnowConvert.Cli.Commands.License;
using Snowflake.SnowConvert.Cli.Commands.Project;
using Snowflake.SnowConvert.Cli.Commands.Selector;
using Snowflake.SnowConvert.Cli.Commands.State;
using Snowflake.SnowConvert.Cli.Commands.Terms;
using Spectre.Console.Cli;

namespace Snowflake.SnowConvert.Cli.Infrastructure.Hosting;

[ExcludeFromCodeCoverage]
public static class ConfiguratorExtensions
{
	public static IConfigurator AddCodeCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "code", delegate(IConfigurator<CommandSettings> code)
		{
			code.SetDescription("Manage code migration operations including conversion, deployment, and extraction.");
			code.AddCommand<CodeExtractionCommand>("extract");
			code.AddCommand<CodeConversionCommand>("convert");
			code.AddCommand<AddCommand>("add");
			code.AddCommand<CodeDeployCommand>("deploy");
		});
		return config;
	}

	public static IConfigurator AddAiConvertCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "ai-convert", delegate(IConfigurator<CommandSettings> aiConvert)
		{
			aiConvert.SetDescription("AI-powered code conversion improvement. Requires CREATE MIGRATION privilege and a warehouse configured in the connection.");
			aiConvert.AddCommand<AiVerificationStartCommand>("start");
			aiConvert.AddCommand<AiVerificationStatusCommand>("status");
			aiConvert.AddCommand<AiVerificationCancelCommand>("cancel");
			aiConvert.AddCommand<AiVerificationListCommand>("list");
			aiConvert.AddCommand<AiVerificationAcceptCommand>("accept");
		});
		return config;
	}

	public static IConfigurator AddEtlAiConvertCommands(this IConfigurator config)
	{
		if (!FeatureProtection.IsEnabled(FeatureProtection.Feature.EtlVerification))
		{
			return config;
		}
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "etl-ai-convert", delegate(IConfigurator<CommandSettings> etlAiConvert)
		{
			etlAiConvert.SetDescription("AI-powered verification and fixing of converted ETL packages (DBT models).");
			etlAiConvert.AddCommand<EtlVerificationStartCommand>("start");
			etlAiConvert.AddCommand<EtlVerificationStatusCommand>("status");
			etlAiConvert.AddCommand<EtlVerificationListCommand>("list");
		});
		return config;
	}

	public static IConfigurator AddProjectCommands(this IConfigurator config)
	{
		config.AddCommand<ProjectInitCommand>("init");
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "project", delegate(IConfigurator<CommandSettings> project)
		{
			project.SetDescription("View and manage project configuration and metadata.");
			project.AddCommand<ProjectInfoCommand>("info");
			project.AddCommand<ProjectSetDefaultConnectionCommand>("set-default-connection");
		});
		return config;
	}

	public static IConfigurator AddConnectionCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "connection", delegate(IConfigurator<CommandSettings> connection)
		{
			connection.SetDescription("Manage source database connections for migration projects.");
			connection.AddCommand<AddRedshiftConnectionCommand>("add-redshift");
			connection.AddCommand<AddSqlServerConnectionCommand>("add-sql-server");
			connection.AddCommand<SetDefaultConnectionCommand>("set-default");
			connection.AddCommand<ListConnectionCommand>("list");
			connection.AddCommand<TestConnectionCommand>("test");
		});
		return config;
	}

	public static IConfigurator AddGitCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "git", delegate(IConfigurator<CommandSettings> git)
		{
			git.SetDescription("Manage git workflow for iterative conversions");
			git.AddCommand<GitEnableCommand>("enable");
		});
		return config;
	}

	public static IConfigurator AddDataCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "data", delegate(IConfigurator<CommandSettings> data)
		{
			data.SetDescription("Manage data migration operations.");
			data.AddGatedCommand<CloudDataMigrateCommand, CloudDataMigrateCommandSettings>(FeatureProtection.Feature.CloudDataMigration, "cloud-migrate");
			data.AddGatedCommand<CloudDataMigrationStatusCommand, CloudDataMigrationStatusSettings>(FeatureProtection.Feature.CloudDataMigration, "cloud-migrate-status");
			data.AddCommand<LocalDataMigrationCommand>("migrate");
			data.AddCommand<LocalDataValidationCommand>("validate");
		});
		return config;
	}

	public static IConfigurator AddStateCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "state", delegate(IConfigurator<CommandSettings> state)
		{
			state.SetDescription("Manage state of code units in the project");
			state.AddCommand<StateEnableCommand>("enable");
			state.AddCommand<StateDisableCommand>("disable");
		});
		return config;
	}

	public static IConfigurator AddLicenseCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "license", delegate(IConfigurator<CommandSettings> license)
		{
			license.SetDescription("Manage license operations.");
			license.AddCommand<InstallLicenseCommand>("install");
		});
		return config;
	}

	public static IConfigurator AddSelectorCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "object-selector", delegate(IConfigurator<CommandSettings> selector)
		{
			selector.SetDescription("Manage selector operations.");
			selector.AddCommand<ObjectSelectorCommand>("create");
		});
		return config;
	}

	public static IConfigurator AddTermsCommands(this IConfigurator config)
	{
		Spectre.Console.Cli.ConfiguratorExtensions.AddBranch(config, "terms", delegate(IConfigurator<CommandSettings> terms)
		{
			terms.SetDescription("View and accept terms and conditions.\n\nFor CI/CD environments, set SCAI_ACCEPT_TERMS=true to accept automatically.");
			terms.SetDefaultCommand<TermsShowCommand>();
			terms.AddCommand<TermsAcceptCommand>("accept");
		});
		return config;
	}

	private static IConfigurator<TSettings> AddGatedCommand<TCommand, TSettings>(this IConfigurator<TSettings> config, FeatureProtection.Feature feature, string commandName) where TCommand : class, ICommandLimiter<TSettings> where TSettings : CommandSettings
	{
		if (FeatureProtection.IsEnabled(feature))
		{
			config.AddCommand<TCommand>(commandName);
		}
		return config;
	}
}
