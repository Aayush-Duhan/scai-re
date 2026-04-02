using System;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Utils;

public static class SnowflakeMessagesInterpreter
{
	public static bool OperationFailedDueToConnectionError(string? result)
	{
		return result?.Contains("unable to connect", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool OperationFailedDueIncorrectCredentials(string? result)
	{
		return result?.Contains("incorrect username or password", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool OperationFailedDueToMissingMigrationAgentJob(string? result)
	{
		return result?.Contains("migration agent job", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool ObjectCreationResultIndicatesSuccess(string? result, bool allowAlreadyExists = true)
	{
		if (result == null)
		{
			return false;
		}
		if (!result.Contains("created"))
		{
			if (allowAlreadyExists)
			{
				return result.Contains("already exists");
			}
			return false;
		}
		return true;
	}

	public static bool ServiceCreationResultIndicatesSuccess(string? result)
	{
		if (result == null)
		{
			return false;
		}
		if (!result.StartsWith("Started"))
		{
			return result.EndsWith("successfully created.");
		}
		return true;
	}

	public static bool ServiceDeletionResultIndicatesSuccess(string? result)
	{
		if (result == null)
		{
			return false;
		}
		if (!result.StartsWith("Drop statement executed successfully"))
		{
			return result.EndsWith("successfully dropped.");
		}
		return true;
	}

	public static bool OperationFailedDueToMissingDatabase(string? result)
	{
		return result?.Contains("database does not exist or not authorized", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool OperationFailedDueToInsufficientPrivilegesOnAccount(string? result)
	{
		return result?.Contains("insufficient privileges to operate on account", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool OperationFailedDueToInsufficientPrivilegesOnDatabase(string? result)
	{
		return result?.Contains("insufficient privileges to operate on database", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool OperationFailedDueToInsufficientPrivilegesOnSchema(string? result)
	{
		return result?.Contains("insufficient privileges to operate on schema", StringComparison.CurrentCultureIgnoreCase) ?? false;
	}

	public static bool OperationFailedDueToInsufficientPrivilegesOnComputePool(string? result)
	{
		return InsufficientPrivilegesOnComputePoolRegex().IsMatch(result ?? string.Empty);
	}

	public static bool OperationFailedDueToMissingComputePool(string? result)
	{
		return MissingComputePoolRegex().IsMatch(result ?? string.Empty);
	}

	public static bool OperationFailedDueToMissingImageRepository(string? result)
	{
		return MissingImageRepositoryRegex().IsMatch(result ?? string.Empty);
	}

	public static bool OperationFailedDueToMissingImage(string? result)
	{
		return MissingImageRegex().IsMatch(result ?? string.Empty);
	}

	public static bool OperationFailedDueToUnavailableStage(string? result)
	{
		return MissingStageRegex().IsMatch(result ?? string.Empty);
	}

	[GeneratedRegex(".*compute pool.*does not exist or operation not authorized.*", RegexOptions.IgnoreCase, "en-US")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
	private static Regex InsufficientPrivilegesOnComputePoolRegex()
	{
		return _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__InsufficientPrivilegesOnComputePoolRegex_0.Instance;
	}

	[GeneratedRegex(".*compute pool.*does not exist or not authorized.*", RegexOptions.IgnoreCase, "en-US")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
	private static Regex MissingComputePoolRegex()
	{
		return _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingComputePoolRegex_1.Instance;
	}

	[GeneratedRegex(".*image repository.*does not exist or not authorized.*", RegexOptions.IgnoreCase, "en-US")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
	private static Regex MissingImageRepositoryRegex()
	{
		return _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingImageRepositoryRegex_2.Instance;
	}

	[GeneratedRegex(".*image .* not found. Please verify the image exists.*", RegexOptions.IgnoreCase, "en-US")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
	private static Regex MissingImageRegex()
	{
		return _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingImageRegex_3.Instance;
	}

	[GeneratedRegex(".*stage .* does not exist or not authorized.*", RegexOptions.IgnoreCase, "en-US")]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "9.0.13.10609")]
	private static Regex MissingStageRegex()
	{
		return _003CRegexGenerator_g_003EF3C1849B0235584C1CF4A15BF99FC77E4FC205A16C4A6AD42406F417764C8C737__MissingStageRegex_4.Instance;
	}
}
