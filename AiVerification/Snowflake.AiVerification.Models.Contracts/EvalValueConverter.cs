using System;

namespace Snowflake.AiVerification.Models.Contracts;

public static class EvalValueConverter
{
	public static Eval FromString(string value)
	{
		if (value.Equals("PASS"))
		{
			return Eval.PASS;
		}
		if (value.Equals("FAIL"))
		{
			return Eval.FAIL;
		}
		throw new NotImplementedException("Could not convert value to type Eval: '" + value + "'");
	}

	public static Eval? FromStringOrDefault(string value)
	{
		if (value.Equals("PASS"))
		{
			return Eval.PASS;
		}
		if (value.Equals("FAIL"))
		{
			return Eval.FAIL;
		}
		return null;
	}

	public static string ToJsonValue(Eval value)
	{
		return value switch
		{
			Eval.PASS => "PASS", 
			Eval.FAIL => "FAIL", 
			_ => throw new NotImplementedException($"Value could not be handled: '{value}'"), 
		};
	}
}
