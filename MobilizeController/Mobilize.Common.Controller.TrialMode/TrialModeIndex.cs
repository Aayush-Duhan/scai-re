using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mobilize.Common.Utils.EncryptionUtils;

namespace Mobilize.Common.Controller.TrialMode;

public class TrialModeIndex
{
	private readonly string inputPath;

	private readonly string outputPath;

	private readonly Dictionary<string, TrialModeIndexObject> objects;

	private static readonly string[] newlines = new string[3] { "\r\n", "\r", "\n" };

	public TrialModeIndex(string inputPath, string outputPath, List<TrialModeIndexObject> objects)
	{
		this.inputPath = inputPath;
		this.outputPath = outputPath;
		this.objects = new Dictionary<string, TrialModeIndexObject>();
		foreach (TrialModeIndexObject @object in objects)
		{
			this.objects[@object.Id] = @object;
		}
	}

	public IEnumerable<TrialModeObjectHeader> GetHeaders()
	{
		foreach (TrialModeIndexObject value in objects.Values)
		{
			if (value.CanBeShown != false)
			{
				yield return new TrialModeObjectHeader
				{
					ObjectId = value.Id,
					FileName = value.Target.File.Split(Path.DirectorySeparatorChar).Last()
				};
			}
		}
	}

	public TrialModeObject GetObject(string objectId, byte[] aesKey)
	{
		if (!objects.TryGetValue(objectId, out TrialModeIndexObject value))
		{
			return new TrialModeObject
			{
				Error = "Objects not exists."
			};
		}
		if (!value.CanBeShown.HasValue && value.CanBeShown == false)
		{
			return new TrialModeObject
			{
				Error = "There are not sufficients objects that can be shown for previous analysis."
			};
		}
		string fullText = File.ReadAllText(Path.Combine(inputPath, value.Source.File));
		using EncryptedStreamReader encryptedStreamReader = new EncryptedStreamReader(Path.Combine(outputPath, value.Target.File), aesKey);
		string result = encryptedStreamReader.ReadAll().Result;
		return new TrialModeObject
		{
			Original = ExtractLines(fullText, value.Source.BeginsAt, value.Source.EndsAt),
			Converted = ExtractLines(result, value.Target.BeginsAt, value.Target.EndsAt)
		};
	}

	private static string ExtractLines(string fullText, int? beginsAt, int? endsAt)
	{
		string[] array = fullText.Split(newlines, StringSplitOptions.None);
		int num = beginsAt ?? 1;
		int count = (endsAt ?? array.Length) - num + 1;
		IEnumerable<string> values = array.Skip(num - 1).Take(count);
		return string.Join(Environment.NewLine, values);
	}
}
