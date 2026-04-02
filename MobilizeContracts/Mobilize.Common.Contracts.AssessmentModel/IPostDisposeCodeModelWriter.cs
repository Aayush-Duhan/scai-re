using System.Collections.Generic;

namespace Mobilize.Common.Contracts.AssessmentModel;

public interface IPostDisposeCodeModelWriter
{
	void AddCustomProperties(IEnumerable<KeyValuePair<string, string>> customProperties);
}
