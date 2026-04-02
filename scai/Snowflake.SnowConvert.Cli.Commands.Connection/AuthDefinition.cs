using System;
using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvert.Cli.Commands.Connection;

[ExcludeFromCodeCoverage]
public record AuthDefinition<TSettings>(string DisplayName, FieldDescriptor[] Fields, Func<TSettings, object> CreateModel);
