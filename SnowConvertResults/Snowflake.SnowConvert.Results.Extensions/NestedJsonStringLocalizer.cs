using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json.Linq;

namespace Snowflake.SnowConvert.Results.Extensions;

public class NestedJsonStringLocalizer : IStringLocalizer
{
	private readonly string _basePath;

	private readonly Dictionary<string, string> _localizations = new Dictionary<string, string>();

	private bool _loaded;

	public LocalizedString this[string name]
	{
		get
		{
			EnsureLoaded();
			if (!_localizations.TryGetValue(name, out string value))
			{
				return new LocalizedString(name, name, resourceNotFound: true);
			}
			return new LocalizedString(name, value);
		}
	}

	public LocalizedString this[string name, params object[] arguments]
	{
		get
		{
			LocalizedString localizedString = this[name];
			return new LocalizedString(name, string.Format(localizedString.Value, arguments), localizedString.ResourceNotFound);
		}
	}

	public NestedJsonStringLocalizer(string basePath)
	{
		_basePath = basePath;
	}

	private void EnsureLoaded()
	{
		if (_loaded)
		{
			return;
		}
		_loaded = true;
		string path = Path.Combine(_basePath, "en.json");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			JObject token = JObject.Parse(File.ReadAllText(path));
			FlattenJson(token, string.Empty);
		}
		catch
		{
		}
	}

	private void FlattenJson(JToken token, string prefix)
	{
		if (token is JObject jObject)
		{
			{
				foreach (JProperty item in jObject.Properties())
				{
					string prefix2 = (string.IsNullOrEmpty(prefix) ? item.Name : (prefix + "." + item.Name));
					FlattenJson(item.Value, prefix2);
				}
				return;
			}
		}
		if (token.Type == JTokenType.String)
		{
			_localizations[prefix] = token.Value<string>() ?? string.Empty;
		}
	}

	public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
	{
		EnsureLoaded();
		return _localizations.Select<KeyValuePair<string, string>, LocalizedString>((KeyValuePair<string, string> kvp) => new LocalizedString(kvp.Key, kvp.Value));
	}
}
