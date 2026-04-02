namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class WordCountsEntry
{
	public string FileId { get; set; }

	public string Keyword { get; set; }

	public int Count { get; set; }

	public WordCountsEntry(string fileId, string keyword, int count)
	{
		FileId = fileId;
		Keyword = keyword;
		Count = count;
	}
}
