using System;
using Newtonsoft.Json;

namespace Mobilize.Common.Controller.TrialMode;

[Serializable]
public class TrialModeIndexObject
{
	[JsonProperty(Required = Required.Always)]
	public string Id { get; set; }

	[JsonProperty(Required = Required.DisallowNull)]
	public bool? CanBeShown { get; set; }

	[JsonProperty(Required = Required.Always)]
	public TrialModeLocation Source { get; set; }

	[JsonProperty(Required = Required.Always)]
	public TrialModeLocation Target { get; set; }
}
