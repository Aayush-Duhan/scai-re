namespace Snowflake.SnowConvert.Cli.Console.Writers;

public interface IResultWriter<in TOptions, in TResult> where TOptions : class? where TResult : class
{
	string JobTitle { get; }

	bool SupportsProgressBar { get; }

	void WriteOptions(TOptions options);

	void WriteResults(TResult result);

	string WriteProgressStatus(string? currentAction);
}
