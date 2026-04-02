using System;
using System.Threading.Tasks;
using Snowflake.Chatbot.models;
using Snowflake.SmaDataSource.models;

namespace Snowflake.Chatbot.interfaces;

public interface IChatbot
{
	Task<IpcResponse> AskQuestion(ChatbotQuestion chatbotQuestionModel);

	Task<IpcResponse> AssessmentFilesUploaded(string executionId, Guid connectionId);

	Task<IpcResponse> UploadFilesToStageAndCopyToTable(string directoryPath, string executionId, Guid connectionId);

	Task<IpcResponse> InitialSetup(Guid connectionId);
}
