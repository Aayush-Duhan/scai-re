using System;
using System.Reflection;

namespace Snowflake.AiVerification.Wrappers.HttpClient;

public static class AiVerificationClientUtils
{
	private const string UnknownVersion = "Unknown";

	public static readonly Lazy<string> AppVersion = new Lazy<string>(() => Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "Unknown");
}
