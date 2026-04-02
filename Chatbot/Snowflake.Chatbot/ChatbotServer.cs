using System;
using System.Collections.Generic;
using Mobilize.Common.ElectronCGIAdapter;
using Snowflake.Chatbot.enums;
using Snowflake.Chatbot.helpers;
using Snowflake.Chatbot.models;

namespace Snowflake.Chatbot;

public class ChatbotServer : ICgiServer
{
	public string Prefix => "chatbot";

	private static Chatbot Chatbot => Snowflake.Chatbot.Chatbot.GetInstance();

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeAskQuestion(connection);
		SubscribeInitialSetup(connection);
		SubscribeUploadAssessmentFilesToSnowflake(connection);
		SubscribeAssessmentFilesUploaded(connection);
		SubscribeGetExecutionIdFromAssessmentZip(connection);
		SubscribeGetAccountSupportedModels(connection);
	}

	public void SubscribeGetAccountSupportedModels(IExecutionConnection connection)
	{
		connection.OnAsync("getAccountSupportedModels", async delegate(string connectionIdString)
		{
			try
			{
				if (Guid.TryParse(connectionIdString, out var result))
				{
					return await Chatbot.GetAccountSupportedModels(result);
				}
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), "Invalid connection ID.");
			}
			catch (Exception ex)
			{
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), ex.Message);
			}
		});
	}

	public void SubscribeGetExecutionIdFromAssessmentZip(IExecutionConnection connection)
	{
		connection.On("getExecutionIdFromAssessmentZip", delegate(string assessmentZipPath)
		{
			try
			{
				return FileHelper.GetExecutionIdFromAssessmentZip(assessmentZipPath);
			}
			catch (Exception)
			{
				return string.Empty;
			}
		});
	}

	public void SubscribeAssessmentFilesUploaded(IExecutionConnection connection)
	{
		connection.OnAsync("assessmentFilesUploaded", async delegate(Dictionary<string, string> uploadInformation)
		{
			try
			{
				if (uploadInformation.TryGetValue("executionId", out string value) && uploadInformation.TryGetValue("connectionId", out string value2) && Guid.TryParse(value2, out var result))
				{
					return await Chatbot.AssessmentFilesUploaded(value, result);
				}
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), "Invalid upload information provided.");
			}
			catch (Exception ex)
			{
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), ex.Message);
			}
		});
	}

	private void SubscribeUploadAssessmentFilesToSnowflake(IExecutionConnection connection)
	{
		connection.OnAsync("uploadAssessmentFilesToSnowflake", async delegate(Dictionary<string, string> uploadInformation)
		{
			try
			{
				if (uploadInformation.TryGetValue("directoryPath", out string value) && uploadInformation.TryGetValue("executionId", out string value2) && Guid.TryParse(uploadInformation["connectionId"], out var result))
				{
					return await Chatbot.UploadFilesToStageAndCopyToTable(value, value2, result);
				}
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), "Invalid upload information provided.");
			}
			catch (Exception ex)
			{
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), ex.Message);
			}
		});
	}

	private void SubscribeInitialSetup(IExecutionConnection connection)
	{
		connection.OnAsync("initialSetup", async delegate(Dictionary<string, string> setupModel)
		{
			try
			{
				setupModel.TryGetValue("connectionId", out string value);
				if (!Guid.TryParse(value, out var result))
				{
					return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), "Invalid connection ID.");
				}
				if (FileHelper.IsChatbotInitialized(Snowflake.Chatbot.Chatbot.ConnectionDetailsString(result)))
				{
					return ResponseHelper.CreateResponse(ResponseStatus.Success.ToString(), "Chatbot already initialized.");
				}
				return await Chatbot.InitialSetup(result);
			}
			catch (Exception ex)
			{
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), ex.Message);
			}
		});
	}

	private void SubscribeAskQuestion(IExecutionConnection connection)
	{
		connection.OnAsync("askQuestion", async delegate(ChatbotQuestion chatbotQuestion)
		{
			try
			{
				Chatbot.Model = chatbotQuestion.Model;
				return await Chatbot.AskQuestion(chatbotQuestion);
			}
			catch (Exception ex)
			{
				return ResponseHelper.CreateResponse(ResponseStatus.Error.ToString(), ex.Message);
			}
		});
	}
}
