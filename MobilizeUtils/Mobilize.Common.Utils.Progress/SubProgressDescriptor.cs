namespace Mobilize.Common.Utils.Progress;

public struct SubProgressDescriptor
{
	public float Weight { get; set; }

	public IProgressDescriptor Progress { get; set; }

	public SubProgressDescriptor(float weight, IProgressDescriptor progress)
	{
		Weight = weight;
		Progress = progress;
	}
}
