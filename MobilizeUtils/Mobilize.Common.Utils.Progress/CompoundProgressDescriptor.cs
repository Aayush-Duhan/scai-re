using System;
using System.Collections.Generic;
using System.Linq;

namespace Mobilize.Common.Utils.Progress;

public class CompoundProgressDescriptor : IProgressDescriptor
{
	private readonly List<SubProgressDescriptor> subProgressDescriptors = new List<SubProgressDescriptor>();

	public string Title { get; }

	public float Percentage { get; private set; }

	public ProgressStatus Status { get; private set; }

	public string CurrentAction { get; private set; }

	public IEnumerable<IProgressDescriptor> SubProgressDescriptors => subProgressDescriptors.Select((SubProgressDescriptor x) => x.Progress);

	public event ProgressChangedEventHandler ProgressChanged;

	public CompoundProgressDescriptor(string title, IEnumerable<SubProgressDescriptor> subProgressDescriptors = null)
	{
		CurrentAction = string.Empty;
		Title = title;
		Status = ProgressStatus.NotStarted;
		AddSubProgressObjectRange(subProgressDescriptors);
	}

	private void AddSubProgressObjectRange(IEnumerable<SubProgressDescriptor> subProgressObjects)
	{
		if (subProgressObjects == null)
		{
			return;
		}
		foreach (SubProgressDescriptor subProgressObject in subProgressObjects)
		{
			AddSubProgressObject(subProgressObject);
		}
	}

	private void AddSubProgressObject(SubProgressDescriptor subProgress)
	{
		subProgressDescriptors.Add(subProgress);
		subProgress.Progress.ProgressChanged += OnSubProgressChanged;
	}

	private void OnSubProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		Percentage = CalculatePercentage();
		Status = CalculateStatus();
		CurrentAction = e.Progress.CurrentAction;
		this.ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(this));
	}

	private float CalculatePercentage()
	{
		if (Status == ProgressStatus.Completed)
		{
			return 1f;
		}
		float num = subProgressDescriptors.Sum((SubProgressDescriptor p) => p.Weight * p.Progress.Percentage);
		float num2 = subProgressDescriptors.Sum((SubProgressDescriptor p) => p.Weight);
		return Math.Max(Math.Min(num / num2, 1f), 0f);
	}

	private ProgressStatus CalculateStatus()
	{
		if (subProgressDescriptors.All((SubProgressDescriptor s) => s.Progress.Status == ProgressStatus.NotStarted))
		{
			return ProgressStatus.NotStarted;
		}
		if (subProgressDescriptors.All((SubProgressDescriptor s) => s.Progress.Status == ProgressStatus.Completed))
		{
			return ProgressStatus.Completed;
		}
		if (subProgressDescriptors.All((SubProgressDescriptor s) => s.Progress.Status == ProgressStatus.Failed || s.Progress.Status == ProgressStatus.Completed))
		{
			return ProgressStatus.Failed;
		}
		return ProgressStatus.InProgress;
	}
}
