using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestSharp;
using Snowflake.Chatbot.constants;
using Snowflake.Chatbot.enums;
using Snowflake.Chatbot.helpers;
using Snowflake.Chatbot.interfaces;
using Snowflake.Chatbot.models;
using Snowflake.SmaDataSource;
using Snowflake.SmaDataSource.enums;
using Snowflake.SmaDataSource.models;

namespace Snowflake.Chatbot;

public class Chatbot : IChatbot
{
	public Dictionary<string, Dictionary<string, Dictionary<string, List<string>>>> SupportedModels = new Dictionary<string, Dictionary<string, Dictionary<string, List<string>>>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"CROSS_REGION",
			new Dictionary<string, Dictionary<string, List<string>>>(StringComparer.OrdinalIgnoreCase)
			{
				{
					"AWS",
					new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
					{
						{
							"AWS_US",
							new List<string>
							{
								"claude-3-5-sonnet", "llama4-maverick", "llama4-scout", "llama3.1-8b", "llama3.1-70b", "llama3.3-70b", "snowflake-llama-3.3-70b", "llama3.1-405b", "snowflake-llama-3.1-405b", "snowflake-arctic",
								"deepseek-r1", "mistral-large2", "mixtral-8x7b", "mistral-7b"
							}
						},
						{
							"AWS_EU",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AWS_APJ",
							new List<string> { "claude-3-5-sonnet", "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						}
					}
				},
				{
					"AZURE",
					new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
					{
						{
							"AZURE_US",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "llama3.1-405b", "openai-gpt-4.1", "snowflake-arctic", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AZURE_EU",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						}
					}
				},
				{
					"GLOBAL",
					new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase) { 
					{
						"ANY_REGION",
						new List<string> { "All publicly supported GA AI_COMPLETE models globally" }
					} }
				}
			}
		},
		{
			"SPECIFIC_REGION",
			new Dictionary<string, Dictionary<string, List<string>>>(StringComparer.OrdinalIgnoreCase)
			{
				{
					"AWS",
					new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
					{
						{
							"AWS_US_WEST_2",
							new List<string>
							{
								"claude-3-5-sonnet", "llama4-maverick", "llama4-scout", "llama3.1-8b", "llama3.1-70b", "llama3.3-70b", "snowflake-llama-3.3-70b", "llama3.1-405b", "snowflake-llama-3.1-405b", "snowflake-arctic",
								"deepseek-r1", "mistral-large2", "mixtral-8x7b", "mistral-7b"
							}
						},
						{
							"AWS_US_EAST_1",
							new List<string> { "claude-3-5-sonnet", "llama3.1-8b", "llama3.1-70b", "llama3.1-405b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AWS_US_EAST_GOV",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "llama3.1-405b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AWS_EU_CENTRAL_1",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AWS_EU_WEST_1",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AWS_AP_SOUTHEAST_2",
							new List<string> { "claude-3-5-sonnet", "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AWS_AP_NORTHEAST_1",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						}
					}
				},
				{
					"AZURE",
					new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
					{
						{
							"AZURE_EASTUS2",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "llama3.1-405b", "openai-gpt-4.1", "snowflake-arctic", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						},
						{
							"AZURE_WESTEUROPE",
							new List<string> { "llama3.1-8b", "llama3.1-70b", "mistral-large2", "mixtral-8x7b", "mistral-7b" }
						}
					}
				}
			}
		}
	};

	private readonly SnowflakeDataSource dataSource;

	private static Chatbot? _instance;

	public ChatbotModel Model { get; set; }

	public string Database { get; set; } = string.Empty;

	public string Schema { get; set; } = "Chatbot";

	public string DatabaseSchemaDotted
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(Database))
			{
				stringBuilder.Append(Database);
			}
			if (!string.IsNullOrEmpty(Schema))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
				handler.AppendLiteral(".");
				handler.AppendFormatted(Schema);
				stringBuilder2.Append(ref handler);
			}
			return stringBuilder.ToString();
		}
	}

	private List<Tuple<string, string>> ChatHistory { get; }

	public Chatbot()
	{
		ChatHistory = new List<Tuple<string, string>>();
		dataSource = SnowflakeDataSource.GetInstance();
	}

	public async Task<IpcResponse> AskQuestion(ChatbotQuestion chatbotQuestionModel)
	{
		string response = string.Empty;
		SetDatabase(chatbotQuestionModel.ConnectionId);
		if (!DatabaseHelper.SetDatabaseAndSchema(Database, Schema, chatbotQuestionModel.ConnectionId))
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), "Question was not answered because the database and schema for the snowflake account could not be set.");
		}
		IpcResponse ipcResponse = await dataSource.ExecuteStoredProcedure($"CALL {Database}.{Schema}.GET_CHATBOT_RESPONSE(?, ?, ?)", chatbotQuestionModel.ConnectionId, new List<StoredProcedureParam>
		{
			new StoredProcedureParam
			{
				DbType = DbType.String,
				ParameterName = "1",
				Value = chatbotQuestionModel.Model.ToModelString()
			},
			new StoredProcedureParam
			{
				DbType = DbType.String,
				ParameterName = "2",
				Value = chatbotQuestionModel.Question
			},
			new StoredProcedureParam
			{
				DbType = DbType.String,
				ParameterName = "3",
				Value = chatbotQuestionModel.ExecutionId
			}
		});
		ChatHistory.Add(new Tuple<string, string>("user", chatbotQuestionModel.Question));
		Dictionary<string, object>[] data = ipcResponse.Data;
		if (data != null && data.Length > 0 && ipcResponse.Data.First().ContainsKey("GET_CHATBOT_RESPONSE"))
		{
			response = ipcResponse.Data.First()["GET_CHATBOT_RESPONSE"]?.ToString() ?? string.Empty;
		}
		ChatHistory.Add(new Tuple<string, string>("chatbot", response));
		return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Question answered successfully.", new Dictionary<string, object>[1]
		{
			new Dictionary<string, object> { { "GET_CHATBOT_RESPONSE", response } }
		});
	}

	public async Task<IpcResponse> InitialSetup(Guid connectionId)
	{
		FileHelper.InitializeChatbotConfigFile();
		Dictionary<string, object> jsonData = FileHelper.GetJsonFile(FileHelper.TargetConfigFile);
		if (jsonData == null)
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), "Chatbot config file was parsed incorrectly.");
		}
		string connectionDetailsString = ConnectionDetailsString(connectionId);
		if (jsonData.TryGetValue(connectionDetailsString, out object value) && Convert.ToInt32(value) == 1)
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Chatbot setup successfully.");
		}
		SetDatabase(connectionId);
		string text = await ExecuteSetupStepsAsync(connectionId);
		if (text != null)
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), "Chatbot could not be initialized because the infrastructure could not be created." + text);
		}
		jsonData[connectionDetailsString] = 1;
		File.WriteAllText(FileHelper.TargetConfigFile, JsonConvert.SerializeObject(jsonData));
		return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Chatbot setup successfully.");
	}

	private async Task<string?> ExecuteSetupStepsAsync(Guid connectionId)
	{
		if (!(await DatabaseHelper.CreateDbSchema(Database, DatabaseSchemaDotted, connectionId)))
		{
			return " when creating database schema";
		}
		if (!(await DatabaseHelper.CreateTables(Database, DatabaseSchemaDotted, connectionId)))
		{
			return " when creating tables";
		}
		if (!(await DatabaseHelper.InsertDocumentationMetadata(Database, DatabaseSchemaDotted, connectionId)))
		{
			return " when inserting documentation metadata";
		}
		if (!(await DatabaseHelper.GenerateEmbeddingDocumentationMetadata(Database, DatabaseSchemaDotted, connectionId)))
		{
			return " when generating embeddings for documentation metadata";
		}
		if (!(await DatabaseHelper.CreateStoredProcedures(Database, DatabaseSchemaDotted, connectionId)))
		{
			return " when creating stored procedures";
		}
		if (!(await DatabaseHelper.CreateFileFormats(Database, DatabaseSchemaDotted, connectionId)))
		{
			return " when creating file formats";
		}
		return null;
	}

	public async Task<IpcResponse> AssessmentFilesUploaded(string executionId, Guid connectionId)
	{
		SetDatabase(connectionId);
		DatabaseHelper.SetDatabaseAndSchema(Database, Schema, connectionId);
		IpcResponse ipcResponse = await dataSource.ExecuteStoredProcedure(string.Format(Snowflake.Chatbot.constants.Chatbot.QuerySelectExecutionId, Database, Schema), connectionId, new List<StoredProcedureParam>
		{
			new StoredProcedureParam
			{
				DbType = DbType.String,
				ParameterName = "1",
				Value = executionId
			}
		});
		if (ipcResponse.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
		{
			return ipcResponse;
		}
		Dictionary<string, object>[] data = ipcResponse.Data;
		if (data != null && data.Length > 0)
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Assessment files already uploaded.");
		}
		return ResponseHelper.CreateResponse(RestSharp.ResponseStatus.Error.ToString(), "AssessmentFilesNotUploadedYet");
	}

	public async Task<IpcResponse> UploadFilesToStageAndCopyToTable(string directoryPath, string executionId, Guid connectionId)
	{
		DbTransaction transaction = null;
		try
		{
			SetDatabase(connectionId);
			DatabaseHelper.SetDatabaseAndSchema(Database, Schema, connectionId);
			transaction = DatabaseHelper.BeginTransaction(connectionId);
			string stageName = "temp_upload_stage" + DateTime.UtcNow.Ticks;
			await DatabaseHelper.CreateTempStage(stageName, connectionId);
			IpcResponse ipcResponse = DatabaseHelper.InsertDocxTextIntoDetailedReportsTable(Path.Combine(directoryPath, "Reports"), executionId, transaction, connectionId);
			if (ipcResponse.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				if (transaction != null)
				{
					DatabaseHelper.RollbackTransaction(transaction, connectionId);
				}
				return ipcResponse;
			}
			string reference = directoryPath;
			IpcResponse ipcResponse2 = DatabaseHelper.InsertJsonFilesInTables(Path.Combine(new ReadOnlySpan<string>(in reference)), transaction, executionId, connectionId, stageName);
			if (ipcResponse2.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				if (transaction != null)
				{
					DatabaseHelper.RollbackTransaction(transaction, connectionId);
				}
				return ipcResponse2;
			}
			DatabaseHelper.CommitTransaction(transaction, connectionId);
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Assessment files uploaded successfully.");
		}
		catch (Exception ex)
		{
			if (transaction != null)
			{
				DatabaseHelper.RollbackTransaction(transaction, connectionId);
			}
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), ex.Message);
		}
	}

	public async Task<IpcResponse> GetAccountSupportedModels(Guid connectionId)
	{
		_ = 1;
		try
		{
			SetDatabase(connectionId);
			DatabaseHelper.SetDatabaseAndSchema(Database, Schema, connectionId);
			IpcResponse getCurrentRegionDetailsResponse = await dataSource.ExecuteStoredProcedure("select current_region()", connectionId);
			if (getCurrentRegionDetailsResponse.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				return getCurrentRegionDetailsResponse;
			}
			IpcResponse ipcResponse = await dataSource.ExecuteStoredProcedure("SHOW PARAMETERS LIKE 'CORTEX_ENABLED_CROSS_REGION' IN ACCOUNT", connectionId);
			if (ipcResponse.Status.Equals(DataSourceConnectionStatus.Error.ToString()))
			{
				return ipcResponse;
			}
			List<string> value = new List<string>();
			if (getCurrentRegionDetailsResponse.Data?.First().Values.FirstOrDefault(string.Empty) is string text)
			{
				string text2 = ((ipcResponse.Data?.First().Values.ElementAtOrDefault(1) is string text3 && !text3.Equals("DISABLED", StringComparison.OrdinalIgnoreCase)) ? "CROSS_REGION" : "SPECIFIC_REGION");
				string[] source = text.Split('_');
				string text4 = source.FirstOrDefault();
				if (text4 != null)
				{
					if (text2.Equals("CROSS_REGION"))
					{
						string key = string.Join("_", source.Take(2));
						value = SupportedModels[text2][text4][key];
					}
					else
					{
						value = SupportedModels[text2][text4][text];
					}
				}
			}
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Success.ToString(), "Supported IA models fetched successfully.", new Dictionary<string, object>[1]
			{
				new Dictionary<string, object> { { "supported_models", value } }
			});
		}
		catch (Exception ex)
		{
			return ResponseHelper.CreateResponse(Snowflake.Chatbot.enums.ResponseStatus.Error.ToString(), ex.Message);
		}
	}

	private void SetDatabase(Guid connectionId)
	{
		if (!string.IsNullOrEmpty(Database))
		{
			return;
		}
		Dictionary<string, string> connectionDetails = DatabaseHelper.GetConnectionDetails(connectionId);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("sfsmasfsmachatbotsfsmasfsma");
		if (connectionDetails.TryGetValue("user", out var value) && !string.IsNullOrEmpty(value))
		{
			stringBuilder.Append("_" + value.ToUpper());
			if (connectionDetails.TryGetValue("role", out var value2) && !string.IsNullOrEmpty(value2))
			{
				stringBuilder.Append("_" + value2.ToUpper());
			}
		}
		Database = stringBuilder.ToString();
	}

	public static string ConnectionDetailsString(Guid connectionId)
	{
		Dictionary<string, string> connectionDetails = SnowflakeDataSource.GetInstance().GetConnectionDetails(connectionId);
		connectionDetails.TryGetValue("account", out string value);
		connectionDetails.TryGetValue("user", out string value2);
		connectionDetails.TryGetValue("role", out string value3);
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(value);
		}
		if (!string.IsNullOrEmpty(value2))
		{
			stringBuilder.Append("_" + value2);
		}
		if (!string.IsNullOrEmpty(value3))
		{
			stringBuilder.Append("_" + value3);
		}
		return stringBuilder.ToString();
	}

	public static Chatbot GetInstance()
	{
		if (_instance == null)
		{
			_instance = new Chatbot();
		}
		return _instance;
	}
}
