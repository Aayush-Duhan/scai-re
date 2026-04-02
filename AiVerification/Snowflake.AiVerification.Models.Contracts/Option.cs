namespace Snowflake.AiVerification.Models.Contracts;

public struct Option<TType>
{
	public TType Value { get; }

	internal bool IsSet { get; }

	public Option(TType value)
	{
		IsSet = true;
		Value = value;
	}

	public static implicit operator TType(Option<TType> option)
	{
		return option.Value;
	}

	public static implicit operator Option<TType>(TType value)
	{
		return new Option<TType>(value);
	}
}
