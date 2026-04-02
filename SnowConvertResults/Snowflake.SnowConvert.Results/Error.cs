using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Results;

public class Error
{
	internal const string DetailsKey = "Details";

	[JsonProperty("code")]
	public string Code { get; }

	[JsonProperty("category")]
	[JsonConverter(typeof(StringEnumConverter))]
	public ErrorCategory Category { get; }

	[JsonProperty("message")]
	public string Message { get; }

	[JsonProperty("suggestion")]
	public string? Suggestion { get; }

	[JsonIgnore]
	public string? CliSuggestion { get; }

	[JsonIgnore]
	public string? UiSuggestion { get; }

	[JsonProperty("docsUrl")]
	public string? DocsUrl { get; }

	[JsonProperty("context")]
	public IReadOnlyDictionary<string, object> Context { get; }

	[JsonIgnore]
	public string? Details
	{
		get
		{
			if (!Context.TryGetValue("Details", out object value))
			{
				return null;
			}
			return value?.ToString();
		}
	}

	internal Error(string code, ErrorCategory category, string message, string? suggestion = null, string? cliSuggestion = null, string? uiSuggestion = null, string? docsUrl = null, Dictionary<string, object>? context = null)
	{
		Code = code;
		Category = category;
		Message = message;
		Suggestion = suggestion;
		CliSuggestion = cliSuggestion;
		UiSuggestion = uiSuggestion;
		DocsUrl = docsUrl;
		Context = context ?? new Dictionary<string, object>();
	}

	public string? GetSuggestion(SuggestionContext suggestionContext = SuggestionContext.Default)
	{
		return suggestionContext switch
		{
			SuggestionContext.Cli => CliSuggestion, 
			SuggestionContext.Ui => UiSuggestion, 
			_ => Suggestion, 
		};
	}

	public (string template, object[] parameters) ToStructuredLog()
	{
		string text = "Error {Code} ({Category}): {Message}";
		List<object> list = new List<object> { Code, Category, Message };
		if (Context.Count <= 0)
		{
			return (template: text, parameters: list.ToArray());
		}
		string text2 = string.Join(", ", Context.Keys.Select((string key) => key + "={" + key + "}"));
		text = text + " - " + text2;
		list.AddRange(Context.Values);
		return (template: text, parameters: list.ToArray());
	}

	public string ToExceptionMessage()
	{
		string text = $"Error {Code} ({Category}): {Message}";
		if (Context.Count > 0)
		{
			string text2 = string.Join(", ", Context.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kvp) => $"{kvp.Key}={kvp.Value}"));
			text = text + " - " + text2;
		}
		return text;
	}
}
