using System;

namespace Mobilize.Common.Controller.TrialMode;

[Serializable]
public class TrialModeObject
{
	public string Original { get; set; }

	public string Converted { get; set; }

	public string Error { get; set; }
}
