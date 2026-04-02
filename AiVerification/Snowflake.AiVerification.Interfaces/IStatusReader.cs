using System.Threading.Tasks;

namespace Snowflake.AiVerification.Interfaces;

public interface IStatusReader<T>
{
	Task<T> ReadCurrentStatusAsync();
}
