using System;
using System.Collections.Generic;
using System.Linq;

namespace Mobilize.Common.Utils.Progress;

public class SingleProgressDescriptor : ISingleProgressDescriptor, IProgressDescriptor
{
	public string Title { get; }

	public float Percentage { get; private set; }

	public ProgressStatus Status { get; private set; }

	public string CurrentAction { get; private set; }

	public IEnumerable<IProgressDescriptor> SubProgressDescriptors => Enumerable.Empty<IProgressDescriptor>();

	public event ProgressChangedEventHandler ProgressChanged;

	public SingleProgressDescriptor(string title)
	{
		CurrentAction = string.Empty;
		Title = title;
		Status = ProgressStatus.NotStarted;
		Percentage = 0f;
	}

	public void UpdateState(float percentage)
	{
		Update(percentage, null, null);
	}

	public void UpdateState(string currentAction)
	{
		Update(null, currentAction, null);
	}

	public void UpdateState(ProgressStatus status)
	{
		Update(null, null, status);
	}

	public void UpdateState(float percentage, string currentAction)
	{
		Update(percentage, currentAction, null);
	}

	public void UpdateState(float percentage, ProgressStatus status)
	{
		Update(percentage, null, status);
	}

	public void UpdateState(string currentAction, ProgressStatus status)
	{
		Update(null, currentAction, null);
	}

	public void UpdateState(float percentage, string currentAction, ProgressStatus status)
	{
		Update(percentage, currentAction, status);
	}

	private void Update(float? percentage, string currentAction, ProgressStatus? status)
	{
		if (percentage.HasValue)
		{
			Percentage = Math.Max(Math.Min(percentage.Value, 1f), 0f);
		}
		if (currentAction != null)
		{
			CurrentAction = currentAction;
		}
		if (status.HasValue)
		{
			Status = status.Value;
			if (status == ProgressStatus.Completed)
			{
				Percentage = 1f;
			}
		}
		this.ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(this));
	}
}
