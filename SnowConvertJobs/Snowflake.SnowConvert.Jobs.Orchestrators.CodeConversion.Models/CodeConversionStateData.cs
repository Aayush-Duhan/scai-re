using Mobilize.Common.Utils.Progress;
using Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.CodeConversion.Models;

public class CodeConversionStateData : ICloneable<CodeConversionStateData>
{
	public IProgressDescriptor? Descriptor { get; set; }

	public CodeConversionStateData Clone()
	{
		return new CodeConversionStateData
		{
			Descriptor = Descriptor
		};
	}
}
