namespace Snowflake.SnowConvert.Jobs.Services.Project;

internal static class ProjectTemplates
{
	public static string GitIgnore => "# Local configuration (not shared with team)\n.scai/config/project.local.yml\n\n# Temporary files\n*.tmp\n*.bak\n\n# OS files\n.DS_Store\nThumbs.db";

	public static string ExtractionSettings => "# Code Extraction Settings\n# Used by: scai code extract\n\n# Connection to source database\nconnection: \"my-source-db\"\n\n# Extraction filters (optional)\n# schemas:\n#   - RETAIL\n# object_types:\n#   - TABLE\n#   - VIEW";

	public static string DeploymentSettings => "# Code Deployment Settings\n# Used by: scai code deploy\n\n# Connection to Snowflake\nconnection: \"snowflake-dev\"";

	public static string AiVerificationSettings => "# AI Verification Settings\n# Used by: scai ai-verification submit (coming soon)\n\n# batch_size: 100";
}
