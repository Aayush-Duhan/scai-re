using System;

namespace Mobilize.Common.Controller.TrialMode;

[Serializable]
public class TrialModeLocation
{
	public string File { get; set; }

	public int? BeginsAt { get; set; }

	public int? EndsAt { get; set; }
}
