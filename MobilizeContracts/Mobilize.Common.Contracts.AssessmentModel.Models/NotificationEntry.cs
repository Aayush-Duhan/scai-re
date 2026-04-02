using System.Linq;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class NotificationEntry
{
	public const char ArgsSeparator = '¢';

	public string Code { get; }

	public string[] Args { get; }

	public string FileId { get; }

	public string ProjectId { get; }

	public int? Line { get; }

	public int? Column { get; }

	public string NotificationArgs => string.Join('¢'.ToString(), Args.Select((string x) => x.Replace('¢', '_')));

	public NotificationEntry(string code, string[] args, string projectId = null, string fileId = null, int? line = null, int? column = null)
	{
		Code = code;
		Args = args;
		FileId = fileId;
		ProjectId = projectId;
		Line = line;
		Column = column;
	}

	public NotificationEntry(string code, string projectId = null, string fileId = null, int? line = null, int? column = null)
		: this(code, new string[0], projectId, fileId, line, column)
	{
	}

	public override string ToString()
	{
		return $"NotificationEntry=(Code={Code}, Args={NotificationArgs}, FileId={FileId}, ProjectId={ProjectId}, Line={Line}, Column={Column})";
	}
}
