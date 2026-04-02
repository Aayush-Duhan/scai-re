using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Snowflake.SnowConvert.CodeUnitRegistry.Models;

public record CodeUnitStateData
{
	public string? CodeUnitId { get; init; }

	public required string Database { get; init; }

	public required string SchemaName { get; init; }

	public required string ObjectType { get; init; }

	public required string RawName { get; init; }

	public string? Signature { get; init; }

	public string? SourceId { get; init; }

	public string? QualifiedName { get; init; }

	public string? SourcePath { get; init; }

	public string? ConvertedPath { get; init; }

	public string? SnapshotPath { get; init; }

	public string? ExtractionStatus { get; init; }

	public string? ExtractorVersion { get; init; }

	public string? ConversionStatus { get; init; }

	public string? ConverterVersion { get; init; }

	public string? AiVerificationStatus { get; init; }

	public IReadOnlyList<string>? DependsOn { get; init; }

	[CompilerGenerated]
	[SetsRequiredMembers]
	protected CodeUnitStateData(CodeUnitStateData original)
	{
		CodeUnitId = original.CodeUnitId;
		Database = original.Database;
		SchemaName = original.SchemaName;
		ObjectType = original.ObjectType;
		RawName = original.RawName;
		Signature = original.Signature;
		SourceId = original.SourceId;
		QualifiedName = original.QualifiedName;
		SourcePath = original.SourcePath;
		ConvertedPath = original.ConvertedPath;
		SnapshotPath = original.SnapshotPath;
		ExtractionStatus = original.ExtractionStatus;
		ExtractorVersion = original.ExtractorVersion;
		ConversionStatus = original.ConversionStatus;
		ConverterVersion = original.ConverterVersion;
		AiVerificationStatus = original.AiVerificationStatus;
		DependsOn = original.DependsOn;
	}

	public CodeUnitStateData()
	{
	}
}
