using System.Collections.Generic;
using Snowflake.SnowConvert.Jobs.Services.Selectors.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Cli.Services.Selectors;

public interface IObjectSelectorReader
{
	Result<IReadOnlyList<SelectorObject>> ReadSelector(string projectRoot, string selectorFileName);
}
