namespace Mobilize.Common.Contracts.CodeProcessor;

public interface IScopeValidationResult
{
	bool AllValidationsPassed { get; }

	string GetScopeValidationResultsAsJson();
}
