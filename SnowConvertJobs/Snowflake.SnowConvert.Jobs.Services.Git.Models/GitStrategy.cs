namespace Snowflake.SnowConvert.Jobs.Services.Git.Models;

public record GitStrategy(GitFlowType FlowType, string? BaselineBranch = null, string? CommitMessage = null)
{
	public static GitStrategy None => new GitStrategy(GitFlowType.None);

	public static GitStrategy VendorBranch(string commitMessage)
	{
		return new GitStrategy(GitFlowType.VendorBranchUpdate, null, commitMessage);
	}

	public static GitStrategy VendorBranch(string commitMessage, string baselineBranch)
	{
		return new GitStrategy(GitFlowType.VendorBranchUpdate, baselineBranch, commitMessage);
	}

	public static GitStrategy CurrentBranch(string commitMessage)
	{
		return new GitStrategy(GitFlowType.CurrentBranchUpdate, null, commitMessage);
	}
}
