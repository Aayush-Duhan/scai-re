using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using Snowflake.Chatbot.constants;
using Snowflake.Chatbot.enums;
using Snowflake.SmaDataSource;
using Snowflake.SmaDataSource.enums;
using Snowflake.SmaDataSource.models;

namespace Snowflake.Chatbot.helpers;

public class DatabaseHelper
{
	private static readonly SnowflakeDataSource snowflakeDataSource = SnowflakeDataSource.GetInstance();

	public static bool SetDatabaseAndSchema(string databaseName, string schemaName, Guid connectionId)
	{
		if (UseDatabase(databaseName, connectionId).Result)
		{
			return UseSchema(schemaName, connectionId).Result;
		}
		return false;
	}

	private static async Task<bool> UseDatabase(string databaseName, Guid connectionId)
	{
		await snowflakeDataSource.ExecuteQuery("USE DATABASE " + databaseName, connectionId);
		return true;
	}

	private static async Task<bool> UseSchema(string schemaName, Guid connectionId)
	{
		await snowflakeDataSource.ExecuteQuery("USE SCHEMA " + schemaName, connectionId);
		return true;
	}

	public static async Task<bool> CreateStoredProcedures(string database, string dottedSchema, Guid connectionId)
	{
		if (!SetDatabaseAndSchema(database, dottedSchema, connectionId))
		{
			return false;
		}
		Dictionary<string, object?>[]? data = snowflakeDataSource.BeginTransaction(connectionId).Result.Data;
		if (!(((data != null) ? data[0]["transaction"] : null) is DbTransaction dbTransaction))
		{
			return false;
		}
		foreach (string commandSequenceStatement in StoredProcedureStatements.CommandSequenceStatements)
		{
			if (!snowflakeDataSource.ExecuteQuery(commandSequenceStatement, connectionId).Result.Status.Equals(DataSourceConnectionStatus.Connected.ToString()))
			{
				RollbackTransaction(dbTransaction, connectionId);
				return false;
			}
		}
		await snowflakeDataSource.CommitTransaction(dbTransaction, connectionId);
		return true;
	}

	public static async Task<bool> CreateFileFormats(string database, string dottedSchema, Guid connectionId)
	{
		if (!SetDatabaseAndSchema(database, dottedSchema, connectionId))
		{
			return false;
		}
		Dictionary<string, object?>[]? data = snowflakeDataSource.BeginTransaction(connectionId).Result.Data;
		if (!(((data != null) ? data[0]["transaction"] : null) is DbTransaction dbTransaction))
		{
			return false;
		}
		foreach (KeyValuePair<string, string> fileFormat in FileFormatStatements.FileFormats)
		{
			if (!snowflakeDataSource.ExecuteQuery(fileFormat.Value, connectionId).Result.Status.Equals(DataSourceConnectionStatus.Connected.ToString()))
			{
				RollbackTransaction(dbTransaction, connectionId);
				return false;
			}
		}
		await snowflakeDataSource.CommitTransaction(dbTransaction, connectionId);
		return true;
	}

	public static async Task<bool> InsertDocumentationMetadata(string database, string schema, Guid connectionId)
	{
		if (!SetDatabaseAndSchema(database, schema, connectionId))
		{
			return false;
		}
		Dictionary<string, object?>[]? data = snowflakeDataSource.BeginTransaction(connectionId).Result.Data;
		if (!(((data != null) ? data[0]["transaction"] : null) is DbTransaction dbTransaction))
		{
			return false;
		}
		foreach (KeyValuePair<string, string> insert in TableDocumentationMetadataInsertStatements.Inserts)
		{
			if (!snowflakeDataSource.ExecuteQuery(insert.Value, connectionId).Result.Status.Equals(DataSourceConnectionStatus.Connected.ToString()))
			{
				RollbackTransaction(dbTransaction, connectionId);
				return false;
			}
		}
		await snowflakeDataSource.CommitTransaction(dbTransaction, connectionId);
		return true;
	}

	public static async Task<bool> CreateTables(string databaseName, string schemaName, Guid connectionId)
	{
		Dictionary<string, object?>[]? data = snowflakeDataSource.BeginTransaction(connectionId).Result.Data;
		if (!(((data != null) ? data[0]["transaction"] : null) is DbTransaction dbTransaction))
		{
			return false;
		}
		SetDatabaseAndSchema(databaseName, schemaName, connectionId);
		foreach (KeyValuePair<string, string> table in TableCreateStatements.Tables)
		{
			if (!CreateTable(table.Value, connectionId).Result)
			{
				RollbackTransaction(dbTransaction, connectionId);
				return false;
			}
		}
		await snowflakeDataSource.CommitTransaction(dbTransaction, connectionId);
		return true;
	}

	public static async Task<bool> CreateTable(string statement, Guid connectionId)
	{
		await snowflakeDataSource.ExecuteQuery(statement, connectionId);
		return true;
	}

	public static async Task<bool> CreateDbSchema(string databaseName, string schemaName, Guid connectionId)
	{
		_ = 3;
		try
		{
			Dictionary<string, object?>[]? data = (await snowflakeDataSource.BeginTransaction(connectionId)).Data;
			if (!(((data != null) ? data[0]["transaction"] : null) is DbTransaction transaction))
			{
				return false;
			}
			await snowflakeDataSource.ExecuteQuery(string.Format(Snowflake.Chatbot.constants.Chatbot.CreateReplaceDatabase, databaseName), connectionId);
			await snowflakeDataSource.ExecuteQuery(string.Format(Snowflake.Chatbot.constants.Chatbot.CreateReplaceSchema, schemaName), connectionId);
			await snowflakeDataSource.CommitTransaction(transaction, connectionId);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static async Task<bool> GenerateEmbeddingDocumentationMetadata(string database, string dottedSchema, Guid connectionId)
	{
		if (!SetDatabaseAndSchema(database, dottedSchema, connectionId))
		{
			return false;
		}
		await snowflakeDataSource.ExecuteQuery("  UPDATE documentation_metadata\nSET embedding = SNOWFLAKE.CORTEX.EMBED_TEXT_768('e5-base-v2', documentation_text)\nWHERE embedding IS NULL;", connectionId);
		return true;
	}

	public static DbTransaction? BeginTransaction(Guid connectionId)
	{
		Dictionary<string, object?>[]? data = snowflakeDataSource.BeginTransaction(connectionId).Result.Data;
		return ((data != null) ? data[0]["transaction"] : null) as DbTransaction;
	}

	public static Task<IpcResponse> CreateTempStage(string stageName, Guid connectionId)
	{
		return snowflakeDataSource.ExecuteQuery($"CREATE TEMP STAGE IF NOT EXISTS {stageName}", connectionId);
	}

	public static async Task<IpcResponse> InsertDetailedReportsTuple(string executionId, string bodyText, Guid connectionId)
	{
		return await snowflakeDataSource.ExecuteStoredProcedure("INSERT INTO DETAILEDREPORTS (EXECUTION_ID, REPORT_TEXT) VALUES (?, ?)", connectionId, new List<StoredProcedureParam>
		{
			new StoredProcedureParam
			{
				DbType = DbType.String,
				ParameterName = "1",
				Value = executionId
			},
			new StoredProcedureParam
			{
				DbType = DbType.String,
				ParameterName = "2",
				Value = bodyText
			}
		});
	}

	public static async void RollbackTransaction(DbTransaction? transaction, Guid connectionId)
	{
		if (transaction != null)
		{
			await snowflakeDataSource.RollbackTransaction(transaction, connectionId);
		}
	}

	public static async void CommitTransaction(DbTransaction? transaction, Guid connectionId)
	{
		if (transaction != null)
		{
			await snowflakeDataSource.CommitTransaction(transaction, connectionId);
		}
	}

	public static IpcResponse InsertDocxTextIntoDetailedReportsTable(string directoryPath, string executionId, DbTransaction? transaction, Guid connectionId)
	{
		string[] filePaths = FileHelper.GetFilePaths(directoryPath, "*.*", ".docx");
		foreach (string text in filePaths)
		{
			string fileName = Path.GetFileName(text);
			if (!TableCreateStatements.AssessmentFiles.ContainsKey(fileName))
			{
				continue;
			}
			if (!File.Exists(text))
			{
				return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), $"File not found: {text}");
			}
			string textFromWordDocument = WordDocHelper.GetTextFromWordDocument(text);
			if (string.IsNullOrWhiteSpace(textFromWordDocument))
			{
				continue;
			}
			IpcResponse result = InsertDetailedReportsTuple(executionId, textFromWordDocument, connectionId).Result;
			if (result.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				if (transaction != null)
				{
					RollbackTransaction(transaction, connectionId);
				}
				return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), $"Failed to insert document {fileName}: {result.Message}");
			}
		}
		return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Docx files uploaded successfully.");
	}

	public static IpcResponse InsertJsonFilesInTables(string directoryPath, DbTransaction? transaction, string executionId, Guid connectionId, string stageName)
	{
		string text = FileHelper.GetFilePaths(directoryPath, "AssessmentFiles_*-*-*-*-*.zip", string.Empty).FirstOrDefault();
		if (text == null || !File.Exists(text))
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), $"File not found: {text}");
		}
		string text2 = Path.Combine(FileHelper.TargetConfigDirectory, "tmp", Guid.NewGuid().ToString());
		if (!Path.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		ZipFile.ExtractToDirectory(text, text2);
		string[] filePaths = FileHelper.GetFilePaths(text2, "*.json", string.Empty);
		foreach (string text3 in filePaths)
		{
			string fileName = Path.GetFileName(text3);
			if (!TableCreateStatements.AssessmentFiles.TryGetValue(fileName, out string value))
			{
				continue;
			}
			if (!File.Exists(text3))
			{
				return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), $"File not found: {text3}");
			}
			string text4 = string.Format(Snowflake.Chatbot.constants.Chatbot.PutFileInTempStageQuery, text3.Replace("\\", "/"), stageName);
			IpcResponse ipcResponse = snowflakeDataSource.ExecuteNonAsyncQuery(text4, connectionId);
			if (ipcResponse.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				if (transaction != null)
				{
					RollbackTransaction(transaction, connectionId);
				}
				return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), $"Not able to upload file: {text3} to stage ({text4}). {ipcResponse.Message}");
			}
			string text5 = string.Empty;
			if (TableCreateStatements.TableColumns.TryGetValue(value, out Dictionary<string, object> value2) && value2.TryGetValue("columns", out var value3) && value3 is Dictionary<string, object>[] array)
			{
				Dictionary<string, object>[] array2 = array;
				foreach (Dictionary<string, object> dictionary in array2)
				{
					if (!text5.IsNullOrEmpty())
					{
						text5 += ",";
					}
					text5 = ((dictionary.TryGetValue("type", out var value4) && value4 is string text6 && !string.IsNullOrEmpty(text6) && !text6.StartsWith("VARCHAR", StringComparison.OrdinalIgnoreCase)) ? (text5 + $"NULLIF($1:{dictionary["name"]}, '')") : ((!dictionary.TryGetValue("name", out var value5) || !value5.Equals("ExecutionId")) ? (text5 + $"$1:{dictionary["name"]}") : (text5 + "'" + executionId + "' AS EXECUTIONID")));
				}
			}
			string copyJsonFileIntoTableExecutionIdQuery = Snowflake.Chatbot.constants.Chatbot.CopyJsonFileIntoTableExecutionIdQuery;
			global::_003C_003Ey__InlineArray4<object> buffer = default(global::_003C_003Ey__InlineArray4<object>);
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 0) = value;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 1) = text5;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 2) = fileName;
			global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer, 3) = stageName;
			string text7 = string.Format(copyJsonFileIntoTableExecutionIdQuery, global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray4<object>, object>(in buffer, 4));
			IpcResponse result = snowflakeDataSource.ExecuteQuery(text7, connectionId).Result;
			if (result.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				if (transaction != null)
				{
					RollbackTransaction(transaction, connectionId);
				}
				string status = Snowflake.Chatbot.enums.ResponseStatus.Error.ToString();
				global::_003C_003Ey__InlineArray4<object> buffer2 = default(global::_003C_003Ey__InlineArray4<object>);
				global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer2, 0) = text3;
				global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer2, 1) = value;
				global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer2, 2) = text7;
				global::_003CPrivateImplementationDetails_003E.InlineArrayElementRef<global::_003C_003Ey__InlineArray4<object>, object>(ref buffer2, 3) = result.Message;
				return ResponseHelper.CreateResponse(status, string.Format("Not able to copy file: {0} to table: {1} ({2}). {3}", global::_003CPrivateImplementationDetails_003E.InlineArrayAsReadOnlySpan<global::_003C_003Ey__InlineArray4<object>, object>(in buffer2, 4)));
			}
		}
		return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Csv files uploaded successfully.");
	}

	public static Dictionary<string, string> GetConnectionDetails(Guid connectionId)
	{
		return snowflakeDataSource.GetConnectionDetails(connectionId);
	}
}
