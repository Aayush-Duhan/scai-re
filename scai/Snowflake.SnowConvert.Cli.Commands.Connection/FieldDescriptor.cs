using System;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

[ExcludeFromCodeCoverage]
public record FieldDescriptor(string Name, bool Required, string Flag, string? DefaultValue = null, bool Secret = false, string? PromptLabel = null, Func<string?, object?>? Converter = null);
