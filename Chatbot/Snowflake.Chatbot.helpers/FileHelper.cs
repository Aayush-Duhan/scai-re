using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Snowflake.Chatbot.helpers;

public static class FileHelper
{
	public static readonly string UserDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

	public static readonly string TargetConfigDirectory = Path.Combine(UserDirectory, ".smachatbot");

	public static readonly string TargetConfigFile = Path.Combine(TargetConfigDirectory, "config.json");

	public static void InitializeChatbotConfigFile()
	{
		if (!File.Exists(TargetConfigFile))
		{
			if (!Directory.Exists(TargetConfigDirectory))
			{
				Directory.CreateDirectory(TargetConfigDirectory);
			}
			Dictionary<string, object> value = new Dictionary<string, object>();
			File.WriteAllText(TargetConfigFile, JsonConvert.SerializeObject(value));
		}
	}

	public static Dictionary<string, object>? GetJsonFile(string path)
	{
		return JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(path));
	}

	public static bool IsChatbotInitialized(string connectionDetailsString)
	{
		if (!Directory.Exists(TargetConfigDirectory))
		{
			Directory.CreateDirectory(TargetConfigDirectory);
		}
		if (File.Exists(TargetConfigFile))
		{
			Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(TargetConfigFile));
			if (dictionary != null && dictionary.TryGetValue(connectionDetailsString, out var value))
			{
				return Convert.ToInt32(value) == 1;
			}
			return false;
		}
		InitializeChatbotConfigFile();
		return false;
	}

	public static string[] GetFilePaths(string directoryPath, string searchPattern, string endsWith)
	{
		if (string.IsNullOrEmpty(endsWith))
		{
			Directory.GetFiles(directoryPath, searchPattern);
		}
		return (from file in Directory.GetFiles(directoryPath, searchPattern)
			where file.EndsWith(endsWith, StringComparison.OrdinalIgnoreCase)
			select file).ToArray();
	}

	public static string GetExecutionIdFromAssessmentZip(string assessmentPath)
	{
		try
		{
			string text = Directory.GetFiles(assessmentPath, "*.zip").FirstOrDefault(delegate(string file)
			{
				string? fileName = Path.GetFileName(file);
				Guid result;
				return fileName != null && fileName.StartsWith("AssessmentFiles_") && Guid.TryParse(Path.GetFileName(file)?.Substring(16, 36), out result);
			});
			if (text == null)
			{
				return string.Empty;
			}
			return Path.GetFileName(text)?.Substring(16, 36) ?? string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}
}
