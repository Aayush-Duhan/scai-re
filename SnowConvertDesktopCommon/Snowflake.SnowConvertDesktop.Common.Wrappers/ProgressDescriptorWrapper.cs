using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Utils.Progress;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvertDesktop.Common.Wrappers;

[Serializable]
public class ProgressDescriptorWrapper : IProgressDescriptor
{
	public string Title { get; set; }

	public float Percentage { get; set; }

	public ProgressStatus Status { get; set; }

	public string CurrentAction { get; set; }

	public IEnumerable<ProgressDescriptorWrapper> SubProgressDescriptors { get; set; }

	IEnumerable<IProgressDescriptor> IProgressDescriptor.SubProgressDescriptors => SubProgressDescriptors;

	public event ProgressChangedEventHandler? ProgressChanged;

	public ProgressDescriptorWrapper(IProgressDescriptor progressDescriptor)
		: this(progressDescriptor.Title, progressDescriptor.Percentage, progressDescriptor.Status, progressDescriptor.CurrentAction, WrapSubProgressDescriptors(progressDescriptor.SubProgressDescriptors))
	{
	}

	[JsonConstructor]
	public ProgressDescriptorWrapper(string title, float percentage, ProgressStatus status, string currentAction, IEnumerable<ProgressDescriptorWrapper> subProgressDescriptors)
	{
		Title = title;
		Percentage = percentage;
		Status = status;
		CurrentAction = currentAction;
		SubProgressDescriptors = subProgressDescriptors;
	}

	public static CodeProcessorMessage CreateProgressDescriptorMessage(IProgressDescriptor progressDescriptor, bool isResponse, bool isScopeValidationProgress)
	{
		return new CodeProcessorMessage(CreateCorrespondingTag(isResponse, isScopeValidationProgress), new ProgressDescriptorWrapper(progressDescriptor));
	}

	public ProgressDescriptorWrapper UpdateWithFinalStatus(FinalResult finalResult)
	{
		List<ProgressDescriptorWrapper> subProgressDescriptors = SubProgressDescriptors.Select((ProgressDescriptorWrapper descriptor) => descriptor.UpdateWithFinalStatus(finalResult)).ToList();
		ProgressStatus status = CombineProgressStatusWithFinalResult(Status, finalResult, subProgressDescriptors);
		return new ProgressDescriptorWrapper(Title, Percentage, status, CurrentAction, subProgressDescriptors);
	}

	private static ProgressStatus CombineProgressStatusWithFinalResult(ProgressStatus progressStatus, FinalResult finalResult, IReadOnlyCollection<ProgressDescriptorWrapper> subProgressDescriptors)
	{
		if ((uint)(progressStatus - 2) <= 1u)
		{
			return progressStatus;
		}
		if (subProgressDescriptors.Any((ProgressDescriptorWrapper descriptor) => descriptor.Status == ProgressStatus.Failed))
		{
			return ProgressStatus.Failed;
		}
		if (subProgressDescriptors.Count > 1 && subProgressDescriptors.All((ProgressDescriptorWrapper descriptor) => descriptor.Status == ProgressStatus.Completed))
		{
			return ProgressStatus.Completed;
		}
		if (subProgressDescriptors.Any((ProgressDescriptorWrapper descriptor) => descriptor.Status == ProgressStatus.InProgress))
		{
			progressStatus = ProgressStatus.InProgress;
		}
		if (finalResult != FinalResult.Success)
		{
			return progressStatus;
		}
		return ProgressStatus.Completed;
	}

	private static List<ProgressDescriptorWrapper> WrapSubProgressDescriptors(IEnumerable<IProgressDescriptor> progressDescriptors)
	{
		return progressDescriptors.Select((IProgressDescriptor subProgressDescriptor) => new ProgressDescriptorWrapper(subProgressDescriptor)).ToList();
	}

	private static string CreateCorrespondingTag(bool isResponse, bool isScopeValidationProgress)
	{
		if (isScopeValidationProgress)
		{
			if (!isResponse)
			{
				return "scopeValidationProgressDescriptorUpdate";
			}
			return "scopeValidationProgressDescriptorResponse";
		}
		if (!isResponse)
		{
			return "progressDescriptorUpdate";
		}
		return "progressDescriptorResponse";
	}
}
