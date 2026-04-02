using System.Collections.Generic;

namespace Snowflake.SnowConvertDesktop.Common.Models;

public class SmaCodeProcessProgressDescriptor
{
	public required string Title { get; set; }

	public double Percentage { get; set; }

	public SmaCodeProcessStepStatus Status { get; set; }

	public required string CurrentAction { get; set; }

	public List<SmaCodeProcessProgressDescriptor> SubProgressDescriptors { get; set; } = new List<SmaCodeProcessProgressDescriptor>();
}
