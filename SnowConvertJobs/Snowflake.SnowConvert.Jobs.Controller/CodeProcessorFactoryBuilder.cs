using System;
using System.Collections.Generic;
using System.Linq;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Product.Licensing.Manager.DTOs;
using Snowflake.SnowConvert.Jobs.Controller.Configuration;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Controller;

public static class CodeProcessorFactoryBuilder
{
	private static readonly (IsolatedCodeProcessorType Type, Func<LicensingConfiguration, string> LicensingNameMapping)[] CodeProcessorConfigs = new(IsolatedCodeProcessorType, Func<LicensingConfiguration, string>)[16]
	{
		(IsolatedCodeProcessorType.Teradata, (LicensingConfiguration c) => c.TeradataLicensingName),
		(IsolatedCodeProcessorType.Oracle, (LicensingConfiguration c) => c.OracleLicensingName),
		(IsolatedCodeProcessorType.SqlServer, (LicensingConfiguration c) => c.SqlServerLicensingName),
		(IsolatedCodeProcessorType.Redshift, (LicensingConfiguration c) => c.RedshiftLicensingName),
		(IsolatedCodeProcessorType.BigQuery, (LicensingConfiguration c) => c.BigQueryLicensingName),
		(IsolatedCodeProcessorType.AzureSynapse, (LicensingConfiguration c) => c.SynapseLicensingName),
		(IsolatedCodeProcessorType.Sybase, (LicensingConfiguration c) => c.SybaseLicensingName),
		(IsolatedCodeProcessorType.Greenplum, (LicensingConfiguration c) => c.GreenplumLicensingName),
		(IsolatedCodeProcessorType.Databricks, (LicensingConfiguration c) => c.DatabricksLicensingName),
		(IsolatedCodeProcessorType.Spark, (LicensingConfiguration c) => c.DatabricksLicensingName),
		(IsolatedCodeProcessorType.Postgresql, (LicensingConfiguration c) => c.PostgresqlLicensingName),
		(IsolatedCodeProcessorType.Netezza, (LicensingConfiguration c) => c.NetezzaLicensingName),
		(IsolatedCodeProcessorType.Vertica, (LicensingConfiguration c) => c.VerticaLicensingName),
		(IsolatedCodeProcessorType.Hive, (LicensingConfiguration c) => c.HiveLicensingName),
		(IsolatedCodeProcessorType.Db2, (LicensingConfiguration c) => c.Db2LicensingName),
		(IsolatedCodeProcessorType.Python, (LicensingConfiguration c) => c.PythonLicensingName)
	};

	private static IsolatedCodeProcessorFactory CreateIsolatedCodeProcessorFactory(IsolatedCodeProcessorType type, string environment, LicensingConfiguration config, string licensingName, bool throwCodeProcessorExceptions, bool useStandardOutputFromChildrenProcesses, bool skipLicenseValidation)
	{
		LicenseSettings licenseSettings = new LicenseSettings
		{
			Product = licensingName,
			APIUrl = config.LicensingApiUrl,
			IsOnlineValidation = config.IsOnlineValidation,
			IsDev = (environment != "prod")
		};
		return new IsolatedCodeProcessorFactory(type.ToString(), licenseSettings, delegate(ExecutionMode executionMode)
		{
			bool ignoreLicense = skipLicenseValidation || type == IsolatedCodeProcessorType.Python || (executionMode == ExecutionMode.Assessment && !config.RequestAssessmentLicense.Equals("true", StringComparison.InvariantCultureIgnoreCase));
			return new IsolatedCodeProcessor(type, licenseSettings, config.Environment, ignoreLicense, throwCodeProcessorExceptions, FileSystemUtils.DeleteSnowConvertDesktopProjectFiles, useStandardOutputFromChildrenProcesses, config.PipeName);
		});
	}

	public static List<IsolatedCodeProcessorFactory> CreateAllFactories(LicensingConfiguration config, string environment, bool throwCodeProcessorExceptions = false, bool useStandardOutputFromChildrenProcesses = false, bool skipLicenseValidation = false)
	{
		return CodeProcessorConfigs.Select(((IsolatedCodeProcessorType Type, Func<LicensingConfiguration, string> LicensingNameMapping) pc) => CreateIsolatedCodeProcessorFactory(pc.Type, environment, config, pc.LicensingNameMapping(config), throwCodeProcessorExceptions, useStandardOutputFromChildrenProcesses, skipLicenseValidation)).ToList();
	}
}
