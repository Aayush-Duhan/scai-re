using System;

namespace Snowflake.AiVerification.Models.Contracts;

public static class OutcomeValueConverter
{
	public static Outcome FromString(string value)
	{
		if (value.Equals("SOURCE_DEPENDENCY_EXECUTION_FAILURE"))
		{
			return Outcome.SOURCEDEPENDENCYEXECUTIONFAILURE;
		}
		if (value.Equals("SOURCE_OBJECT_EXECUTION_FAILURE"))
		{
			return Outcome.SOURCEOBJECTEXECUTIONFAILURE;
		}
		if (value.Equals("CONVERTED_DEPENDENCY_FAILURE"))
		{
			return Outcome.CONVERTEDDEPENDENCYFAILURE;
		}
		if (value.Equals("CONVERTED_OBJECT_CORRECT"))
		{
			return Outcome.CONVERTEDOBJECTCORRECT;
		}
		if (value.Equals("CONVERTED_OBJECT_FIXED"))
		{
			return Outcome.CONVERTEDOBJECTFIXED;
		}
		if (value.Equals("CONVERTED_OBJECT_FIX_ATTEMPT_FAILED"))
		{
			return Outcome.CONVERTEDOBJECTFIXATTEMPTFAILED;
		}
		if (value.Equals("SYSTEM_ERROR"))
		{
			return Outcome.SYSTEMERROR;
		}
		if (value.Equals("SAFETY_ERROR"))
		{
			return Outcome.SAFETYERROR;
		}
		throw new NotImplementedException("Could not convert value to type Outcome: '" + value + "'");
	}

	public static Outcome? FromStringOrDefault(string value)
	{
		if (value.Equals("SOURCE_DEPENDENCY_EXECUTION_FAILURE"))
		{
			return Outcome.SOURCEDEPENDENCYEXECUTIONFAILURE;
		}
		if (value.Equals("SOURCE_OBJECT_EXECUTION_FAILURE"))
		{
			return Outcome.SOURCEOBJECTEXECUTIONFAILURE;
		}
		if (value.Equals("CONVERTED_DEPENDENCY_FAILURE"))
		{
			return Outcome.CONVERTEDDEPENDENCYFAILURE;
		}
		if (value.Equals("CONVERTED_OBJECT_CORRECT"))
		{
			return Outcome.CONVERTEDOBJECTCORRECT;
		}
		if (value.Equals("CONVERTED_OBJECT_FIXED"))
		{
			return Outcome.CONVERTEDOBJECTFIXED;
		}
		if (value.Equals("CONVERTED_OBJECT_FIX_ATTEMPT_FAILED"))
		{
			return Outcome.CONVERTEDOBJECTFIXATTEMPTFAILED;
		}
		if (value.Equals("SYSTEM_ERROR"))
		{
			return Outcome.SYSTEMERROR;
		}
		if (value.Equals("SAFETY_ERROR"))
		{
			return Outcome.SAFETYERROR;
		}
		return null;
	}

	public static string ToJsonValue(Outcome value)
	{
		return value switch
		{
			Outcome.SOURCEDEPENDENCYEXECUTIONFAILURE => "SOURCE_DEPENDENCY_EXECUTION_FAILURE", 
			Outcome.SOURCEOBJECTEXECUTIONFAILURE => "SOURCE_OBJECT_EXECUTION_FAILURE", 
			Outcome.CONVERTEDDEPENDENCYFAILURE => "CONVERTED_DEPENDENCY_FAILURE", 
			Outcome.CONVERTEDOBJECTCORRECT => "CONVERTED_OBJECT_CORRECT", 
			Outcome.CONVERTEDOBJECTFIXED => "CONVERTED_OBJECT_FIXED", 
			Outcome.CONVERTEDOBJECTFIXATTEMPTFAILED => "CONVERTED_OBJECT_FIX_ATTEMPT_FAILED", 
			Outcome.SYSTEMERROR => "SYSTEM_ERROR", 
			Outcome.SAFETYERROR => "SAFETY_ERROR", 
			_ => throw new NotImplementedException($"Value could not be handled: '{value}'"), 
		};
	}
}
