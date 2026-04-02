using System;

namespace Mobilize.Common.Utils.Progress;

public class ProgressChangedEventArgs : EventArgs
{
	public IProgressDescriptor Progress { get; }

	public ProgressChangedEventArgs(IProgressDescriptor progress)
	{
		Progress = progress;
	}
}
