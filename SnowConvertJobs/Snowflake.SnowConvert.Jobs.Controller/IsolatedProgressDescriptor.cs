using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mobilize.Common.Utils.Progress;

namespace Snowflake.SnowConvert.Jobs.Controller;

public class IsolatedProgressDescriptor : IProgressDescriptor
{
	private const int TimeoutForFirstUpdateInSeconds = 2;

	private readonly Func<Task<IProgressDescriptor>> requestUpdate;

	private string title = string.Empty;

	private float percentage;

	private string currentAction = string.Empty;

	private ProgressStatus status;

	private IEnumerable<IProgressDescriptor> subProgressDescriptors = new List<IProgressDescriptor>();

	private bool hasBeenUpdatedAtLeastOnce;

	private readonly object lockObject;

	public string Title
	{
		get
		{
			UpdateIfNecessary();
			return title;
		}
	}

	public float Percentage
	{
		get
		{
			UpdateIfNecessary();
			return percentage;
		}
	}

	public ProgressStatus Status
	{
		get
		{
			UpdateIfNecessary();
			return status;
		}
	}

	public string CurrentAction
	{
		get
		{
			UpdateIfNecessary();
			return currentAction;
		}
	}

	public IEnumerable<IProgressDescriptor> SubProgressDescriptors
	{
		get
		{
			UpdateIfNecessary();
			return subProgressDescriptors;
		}
	}

	public event ProgressChangedEventHandler? ProgressChanged;

	public IsolatedProgressDescriptor(Func<Task<IProgressDescriptor>> requestUpdate)
	{
		this.requestUpdate = requestUpdate;
		lockObject = new object();
		hasBeenUpdatedAtLeastOnce = false;
	}

	private void UpdateIfNecessary()
	{
		if (hasBeenUpdatedAtLeastOnce)
		{
			return;
		}
		lock (lockObject)
		{
			try
			{
				hasBeenUpdatedAtLeastOnce = true;
				IProgressDescriptor result = requestUpdate().WaitAsync(TimeSpan.FromSeconds(2L)).Result;
				SetValuesFromAnotherProgressDescriptor(result);
			}
			catch
			{
				hasBeenUpdatedAtLeastOnce = false;
			}
		}
	}

	public void Update(IProgressDescriptor progressDescriptor)
	{
		this.ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(progressDescriptor));
		lock (lockObject)
		{
			hasBeenUpdatedAtLeastOnce = true;
			SetValuesFromAnotherProgressDescriptor(progressDescriptor);
		}
	}

	private void SetValuesFromAnotherProgressDescriptor(IProgressDescriptor progressDescriptor)
	{
		title = progressDescriptor.Title;
		percentage = progressDescriptor.Percentage;
		status = progressDescriptor.Status;
		currentAction = progressDescriptor.CurrentAction;
		subProgressDescriptors = progressDescriptor.SubProgressDescriptors;
	}
}
