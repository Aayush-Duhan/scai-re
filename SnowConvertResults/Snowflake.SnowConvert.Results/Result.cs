using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;

namespace Snowflake.SnowConvert.Results;

public class Result
{
	private static IStringLocalizer? _localizer;

	[JsonProperty("ok")]
	public bool Ok { get; }

	[JsonProperty("error")]
	public Error? Error { get; }

	static Result()
	{
		ScErrors.EnsureInitialized();
	}

	protected Result(bool ok, Error? error)
	{
		Ok = ok;
		Error = error;
	}

	public static void ConfigureLocalization(IStringLocalizer localizer)
	{
		_localizer = localizer;
	}

	public static IStringLocalizer? GetLocalizer()
	{
		return _localizer;
	}

	public static Result Success()
	{
		return new Result(ok: true, null);
	}

	public static Result Failure(string errorCode, params (string key, object value)[] context)
	{
		Error localizedError = GetLocalizedError(errorCode, context);
		return new Result(ok: false, localizedError);
	}

	public static Result Failure(string errorCode, string details, params (string key, object value)[] context)
	{
		(string, object)[] context2 = context.Prepend(("Details", details)).ToArray();
		return Failure(errorCode, context2);
	}

	public static Result Failure(Error error)
	{
		return new Result(ok: false, error);
	}

	public static Error CreateError(string errorCode, params (string key, object value)[] context)
	{
		return GetLocalizedError(errorCode, context);
	}

	public static Error CreateError(string errorCode, string details, params (string key, object value)[] context)
	{
		(string, object)[] context2 = context.Prepend(("Details", details)).ToArray();
		return GetLocalizedError(errorCode, context2);
	}

	internal static Error GetLocalizedError(string errorCode, params (string key, object value)[] context)
	{
		ErrorDefinition definition = ErrorRegistry.GetDefinition(errorCode);
		if (definition == null)
		{
			throw new InvalidOperationException("Error code '" + errorCode + "' is not registered.");
		}
		string message = Localize(definition.MessageTemplate, definition.MessageKey);
		string text = Localize(definition.Suggestion, definition.SuggestionKey);
		string cliSuggestion = Localize(text, definition.CliSuggestionKey);
		string uiSuggestion = Localize(text, definition.UiSuggestionKey);
		return new Error(definition.Code, definition.Category, message, text, cliSuggestion, uiSuggestion, definition.DocsUrl, (context.Length != 0) ? context.ToDictionary(((string key, object value) x) => x.key, ((string key, object value) x) => x.value) : null);
	}

	[return: NotNullIfNotNull("defaultValue")]
	private static string? Localize(string? defaultValue, string? key)
	{
		if (_localizer == null || key == null)
		{
			return defaultValue;
		}
		LocalizedString localizedString = _localizer[key];
		if (!localizedString.ResourceNotFound)
		{
			return localizedString.Value;
		}
		return defaultValue;
	}
}
public class Result<T> : Result
{
	[JsonProperty("data")]
	public T? Data { get; }

	static Result()
	{
		ScErrors.EnsureInitialized();
	}

	private Result(bool ok, T? data, Error? error)
		: base(ok, error)
	{
		Data = data;
	}

	public static Result<T> Success(T value)
	{
		return new Result<T>(ok: true, value, null);
	}

	public new static Result<T> Failure(string errorCode, params (string key, object value)[] context)
	{
		Error localizedError = Result.GetLocalizedError(errorCode, context);
		return new Result<T>(ok: false, default(T), localizedError);
	}

	public new static Result<T> Failure(string errorCode, string details, params (string key, object value)[] context)
	{
		(string, object)[] context2 = context.Prepend(("Details", details)).ToArray();
		return Failure(errorCode, context2);
	}

	public new static Result<T> Failure(Error error)
	{
		return new Result<T>(ok: false, default(T), error);
	}

	public bool TryRead([MaybeNullWhen(false)] out T data, [NotNullWhen(false)] out Error? error)
	{
		if (base.Ok)
		{
			data = Data;
			error = null;
			return true;
		}
		data = default(T);
		error = base.Error;
		return false;
	}
}
