namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Interfaces;

public interface ICloneable<out TData>
{
	TData Clone();
}
