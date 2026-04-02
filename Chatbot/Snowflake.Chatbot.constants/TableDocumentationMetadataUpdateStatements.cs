namespace Snowflake.Chatbot.constants;

public class TableDocumentationMetadataUpdateStatements
{
	public const string Embedding = "  UPDATE documentation_metadata\nSET embedding = SNOWFLAKE.CORTEX.EMBED_TEXT_768('e5-base-v2', documentation_text)\nWHERE embedding IS NULL;";
}
