using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Results;

public class ErrorDefinition
{
	public required string Code { get; init; }

	public required ErrorCategory Category { get; init; }

	public required string MessageTemplate { get; init; }

	public required string MessageKey { get; init; }

	public string? Suggestion { get; init; }

	public string? SuggestionKey { get; init; }

	public string? CliSuggestionKey { get; init; }

	public string? UiSuggestionKey { get; init; }

	public string? DocsUrl { get; init; }

	[SetsRequiredMembers]
	public ErrorDefinition(string code, ErrorCategory category, string messageTemplate, string messageKey, string? suggestion = null, string? suggestionKey = null, string? cliSuggestionKey = null, string? uiSuggestionKey = null, string? docsUrl = null)
	{
		Code = code;
		Category = category;
		MessageTemplate = messageTemplate;
		MessageKey = messageKey;
		Suggestion = suggestion;
		SuggestionKey = suggestionKey;
		CliSuggestionKey = cliSuggestionKey;
		UiSuggestionKey = uiSuggestionKey;
		DocsUrl = docsUrl;
	}
}
