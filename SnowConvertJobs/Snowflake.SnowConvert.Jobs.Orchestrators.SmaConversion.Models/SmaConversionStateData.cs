using Mobilize.Common.Utils.Progress;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.SmaConversion.Models;

public class SmaConversionStateData : ICloneable<SmaConversionStateData>
{
	public IProgressDescriptor? Descriptor { get; set; }

	public SmaConversionStateData Clone()
	{
		return new SmaConversionStateData
		{
			Descriptor = Descriptor
		};
	}
}
