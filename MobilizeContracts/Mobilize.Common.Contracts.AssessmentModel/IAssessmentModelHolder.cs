namespace Mobilize.Common.Contracts.AssessmentModel;

public interface IAssessmentModelHolder
{
	IAssessmentModelReader AssessmentModelReader { get; }

	string AssessmentModelPath { get; }
}
