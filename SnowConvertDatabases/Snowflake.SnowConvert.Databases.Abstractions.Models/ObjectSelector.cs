using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Snowflake.SnowConvert.Databases.Abstractions.Models;

public class ObjectSelector
{
	[JsonProperty(PropertyName = "objectName", Required = Required.Always)]
	public required string ObjectName { get; set; }

	[JsonProperty(PropertyName = "parameters", Required = Required.Always)]
	public required string[] Parameters { get; set; }

	[JsonProperty(PropertyName = "objectType", Required = Required.Always)]
	[JsonConverter(typeof(StringEnumConverter))]
	public required TopLevelObjectType ObjectType { get; set; }

	[JsonProperty(PropertyName = "parentDatabaseName")]
	public string? ParentDatabase { get; set; }

	[JsonProperty(PropertyName = "parentSchemaName")]
	public string? ParentSchema { get; set; }

	[JsonConstructor]
	[SetsRequiredMembers]
	public ObjectSelector(TopLevelObjectType objectType, string objectName, string[] parameters, string? parentSchema = null, string? parentDatabase = null)
	{
		ObjectName = objectName;
		Parameters = parameters;
		ObjectType = objectType;
		ParentDatabase = parentDatabase;
		ParentSchema = parentSchema;
		base._002Ector();
	}

	public string? GetSignatureString()
	{
		if (!ObjectType.IsCallable())
		{
			return null;
		}
		if (Parameters.Length == 0)
		{
			return "()";
		}
		return "(" + string.Join(",", Parameters) + ")";
	}

	public static ObjectSelector Database(string databaseName)
	{
		return new ObjectSelector(TopLevelObjectType.Database, databaseName, Array.Empty<string>());
	}

	public static ObjectSelector Schema(string schemaName, string? parentDatabase = null)
	{
		return new ObjectSelector(TopLevelObjectType.Schema, schemaName, Array.Empty<string>(), null, parentDatabase);
	}

	public static ObjectSelector Table(string tableName, string? parentSchema = null, string? parentDatabase = null)
	{
		return new ObjectSelector(TopLevelObjectType.Table, tableName, Array.Empty<string>(), parentSchema, parentDatabase);
	}

	public static ObjectSelector View(string viewName, string? parentSchema = null, string? parentDatabase = null)
	{
		return new ObjectSelector(TopLevelObjectType.View, viewName, Array.Empty<string>(), parentSchema, parentDatabase);
	}

	public static ObjectSelector MaterializedView(string viewName, string? parentSchema = null, string? parentDatabase = null)
	{
		return new ObjectSelector(TopLevelObjectType.MaterializedView, viewName, Array.Empty<string>(), parentSchema, parentDatabase);
	}

	public static ObjectSelector Function(string functionName, string[]? parameters = null, string? parentSchema = null, string? parentDatabase = null)
	{
		return new ObjectSelector(TopLevelObjectType.Function, functionName, parameters ?? Array.Empty<string>(), parentSchema, parentDatabase);
	}

	public static ObjectSelector Procedure(string procedureName, string[]? parameters = null, string? parentSchema = null, string? parentDatabase = null)
	{
		return new ObjectSelector(TopLevelObjectType.Procedure, procedureName, parameters ?? Array.Empty<string>(), parentSchema, parentDatabase);
	}

	public static ObjectSelector FromMetadata(ObjectMetadataDto metadata)
	{
		return new ObjectSelector(metadata.Type, metadata.Name, metadata.Parameters, metadata.ParentSchema, metadata.ParentDatabase);
	}
}
