namespace Mobilize.Common.Utils.Progress;

public interface ISingleProgressDescriptor : IProgressDescriptor
{
	void UpdateState(float percentage);

	void UpdateState(string currentAction);

	void UpdateState(ProgressStatus status);

	void UpdateState(float percentage, string currentAction);

	void UpdateState(float percentage, ProgressStatus status);

	void UpdateState(string currentAction, ProgressStatus status);

	void UpdateState(float percentage, string currentAction, ProgressStatus status);
}
