using System.Diagnostics.CodeAnalysis;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

[ExcludeFromCodeCoverage]
public readonly struct MaybeError<TError> where TError : class
{
	public bool Ok { get; }

	public TError? Error { get; }

	private MaybeError(TError? error)
	{
		Ok = error == null;
		Error = error;
	}

	public static MaybeError<TError> Failure(TError error)
	{
		return new MaybeError<TError>(error);
	}

	public static MaybeError<TError> NoError()
	{
		return new MaybeError<TError>(null);
	}

	public bool TryRead([MaybeNullWhen(false)] out TError error)
	{
		error = Error;
		return !Ok;
	}
}
