using System.Collections.Generic;

namespace Mobilize.Common.Utils.Progress;

public interface IProgressDescriptor
{
	string Title { get; }

	float Percentage { get; }

	ProgressStatus Status { get; }

	string CurrentAction { get; }

	IEnumerable<IProgressDescriptor> SubProgressDescriptors { get; }

	event ProgressChangedEventHandler ProgressChanged;
}
