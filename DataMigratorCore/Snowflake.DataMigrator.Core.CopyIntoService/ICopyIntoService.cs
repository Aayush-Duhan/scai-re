using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.CopyIntoService;

public interface ICopyIntoService
{
	Task<CopyIntoSummary> ExecuteCopyIntoAsync(CopyIntoSettings settings);
}
