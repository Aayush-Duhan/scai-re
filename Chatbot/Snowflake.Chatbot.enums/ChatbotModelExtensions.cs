namespace Snowflake.Chatbot.enums;

public static class ChatbotModelExtensions
{
	public static string ToModelString(this ChatbotModel model)
	{
		return model switch
		{
			ChatbotModel.Claude4Opus => "claude-4-opus", 
			ChatbotModel.Claude4Sonnet => "claude-4-sonnet", 
			ChatbotModel.Claude37Sonnet => "claude-3-7-sonnet", 
			ChatbotModel.Claude35Sonnet => "claude-3-5-sonnet", 
			ChatbotModel.DeepseekR1 => "deepseek-r1", 
			ChatbotModel.Gemma7b => "gemma-7b", 
			ChatbotModel.Jamba15Mini => "jamba-1.5-mini", 
			ChatbotModel.Jamba15Large => "jamba-1.5-large", 
			ChatbotModel.JambaInstruct => "jamba-instruct", 
			ChatbotModel.Llama270bChat => "llama2-70b-chat", 
			ChatbotModel.Llama38b => "llama3-8b", 
			ChatbotModel.Llama370b => "llama3-70b", 
			ChatbotModel.Llama31_8b => "llama3.1-8b", 
			ChatbotModel.Llama31_70b => "llama3.1-70b", 
			ChatbotModel.Llama31_405b => "llama3.1-405b", 
			ChatbotModel.Llama32_1b => "llama3.2-1b", 
			ChatbotModel.Llama32_3b => "llama3.2-3b", 
			ChatbotModel.Llama33_70b => "llama3.3-70b", 
			ChatbotModel.Llama4Maverick => "llama4-maverick", 
			ChatbotModel.Llama4Scout => "llama4-scout", 
			ChatbotModel.MistralLarge => "mistral-large", 
			ChatbotModel.MistralLarge2 => "mistral-large2", 
			ChatbotModel.Mistral7b => "mistral-7b", 
			ChatbotModel.Mixtral8x7b => "mixtral-8x7b", 
			ChatbotModel.OpenAIGpt41 => "openai-gpt-4.1", 
			ChatbotModel.OpenAIO4Mini => "openai-o4-mini", 
			ChatbotModel.RekaCore => "reka-core", 
			ChatbotModel.RekaFlash => "reka-flash", 
			ChatbotModel.SnowflakeArctic => "snowflake-arctic", 
			ChatbotModel.SnowflakeLlama31_405b => "snowflake-llama-3.1-405b", 
			ChatbotModel.SnowflakeLlama33_70b => "snowflake-llama-3.3-70b", 
			_ => model.ToString(), 
		};
	}
}
