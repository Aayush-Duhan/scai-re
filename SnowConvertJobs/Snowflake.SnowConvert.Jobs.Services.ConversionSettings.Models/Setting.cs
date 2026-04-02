using System.Collections.Generic;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Jobs.Services.ConversionSettings.Models;

public class Setting
{
	[JsonProperty("kind")]
	public required SettingKind Kind { get; set; }

	[JsonProperty("title")]
	public required string Title { get; set; }

	[JsonProperty("group")]
	public string? Group { get; set; }

	[JsonProperty("defaultSubTab")]
	public string? DefaultSubTab { get; set; }

	[JsonProperty("subgroup")]
	public string? Subgroup { get; set; }

	[JsonProperty("cliLongName")]
	public required string CliLongName { get; set; }

	[JsonProperty("cliShortName")]
	public string? CliShortName { get; set; }

	[JsonProperty("engineName")]
	public required string EngineName { get; set; }

	[JsonProperty("helpText")]
	public required string HelpText { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("documentationLinkKey")]
	public string? DocumentationLinkKey { get; set; }

	[JsonProperty("hidden")]
	public bool Hidden { get; set; }

	[JsonProperty("subSettings")]
	public List<Setting>? SubSettings { get; set; }

	[JsonProperty("isOnlyCLI")]
	public bool IsOnlyCLI { get; set; }

	[JsonProperty("isCustom")]
	public bool IsCustom { get; set; }

	[JsonProperty("option")]
	public string? Option { get; set; }

	[JsonProperty("mainSettingEngineName")]
	public string? MainSettingEngineName { get; set; }

	[JsonProperty("optional")]
	public bool Optional { get; set; }

	[JsonProperty("defaultValue")]
	public object? DefaultValue { get; set; }

	[JsonProperty("options")]
	public List<string>? Options { get; set; }

	[JsonProperty("allowsMultipleChoices")]
	public bool? AllowsMultipleChoices { get; set; }

	[JsonProperty("textKind")]
	public string? TextKind { get; set; }

	[JsonProperty("regex")]
	public string? Regex { get; set; }

	[JsonProperty("placeholder")]
	public string? Placeholder { get; set; }

	[JsonProperty("minValue")]
	public double? MinValue { get; set; }

	[JsonProperty("maxValue")]
	public double? MaxValue { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("format")]
	public object? Format { get; set; }
}
