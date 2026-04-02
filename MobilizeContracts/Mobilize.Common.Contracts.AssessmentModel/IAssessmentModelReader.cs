using System.Collections.Generic;
using Mobilize.Common.Contracts.AssessmentModel.Models;

namespace Mobilize.Common.Contracts.AssessmentModel;

public interface IAssessmentModelReader
{
	ICodeModelReader CreateCodeModelReader(string codeProcessorName);

	ProductSession GetProductSession();

	IEnumerable<ExecutionError> ReadExecutionErrors();

	IEnumerable<string> GetAllCodeModelNames();

	IEnumerable<ICodeModelReader> CreateAllCodeModelReaders();
}
