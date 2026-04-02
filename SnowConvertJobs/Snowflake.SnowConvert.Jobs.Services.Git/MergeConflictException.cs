using System;

namespace Snowflake.SnowConvert.Jobs.Services.Git;

public class MergeConflictException : Exception
{
	public string BranchName { get; }

	public MergeConflictException(string branchName)
		: base("Merge conflicts with branch '" + branchName + "'")
	{
		BranchName = branchName;
	}
}
