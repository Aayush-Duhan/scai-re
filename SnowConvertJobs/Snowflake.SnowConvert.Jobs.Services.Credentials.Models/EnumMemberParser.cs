using System;
using System.Linq;
using System.Runtime.Serialization;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public static class EnumMemberParser
{
	public static bool TryParse<TEnum>(string? value, bool ignoreCase, out TEnum result) where TEnum : struct, Enum
	{
		result = default(TEnum);
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		StringComparison comparisonType = (ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
		foreach (TEnum value2 in Enum.GetValues(typeof(TEnum)))
		{
			if (typeof(TEnum).GetField(value2.ToString())?.GetCustomAttributes(typeof(EnumMemberAttribute), inherit: false).FirstOrDefault() is EnumMemberAttribute { Value: not null } enumMemberAttribute && string.Equals(enumMemberAttribute.Value, value, comparisonType))
			{
				result = value2;
				return true;
			}
		}
		if (Enum.TryParse<TEnum>(value, ignoreCase, out result))
		{
			return true;
		}
		return false;
	}

	public static string GetEnumMemberValue<TEnum>(this TEnum enumValue) where TEnum : struct, Enum
	{
		return (typeof(TEnum).GetField(enumValue.ToString())?.GetCustomAttributes(typeof(EnumMemberAttribute), inherit: false).FirstOrDefault() as EnumMemberAttribute)?.Value ?? enumValue.ToString();
	}
}
