using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class LineCountsEntry
{
	public string FileId { get; }

	public LineKind LineKind { get; }

	public int Count { get; }

	public LineCountsEntry(string fileId, LineKind lineKind, int count)
	{
		FileId = fileId;
		LineKind = lineKind;
		Count = count;
	}
}
