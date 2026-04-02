using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mobilize.Common.Controller.Interfaces;
using Newtonsoft.Json;

namespace Mobilize.Common.Controller.TrialMode;

public class TrialModeManager : ITrialModeManager
{
	private const string TrialModeIndexFileName = ".trial-mode-index.json";

	private const string SnowConvertDirectoryTrialModeFile = "SnowConvert";

	private const string TrialModeBase64PrivateKey = "zCXFbH4t4BTRbM4eqx7SGlcUT4xNHP6cd48pkTQY74E=";

	private readonly Dictionary<string, TrialModeIndex> indicesByOutputPath;

	public byte[] TrialModePrivateKey { get; }

	public bool ShouldEncryptedFilesBeGenerated { get; }

	public string PipeName { get; set; }

	public TrialModeManager(bool shouldEncryptedFilesBeGenerated, string pipeName)
	{
		ShouldEncryptedFilesBeGenerated = shouldEncryptedFilesBeGenerated;
		TrialModePrivateKey = Convert.FromBase64String("zCXFbH4t4BTRbM4eqx7SGlcUT4xNHP6cd48pkTQY74E=");
		indicesByOutputPath = new Dictionary<string, TrialModeIndex>();
		PipeName = pipeName;
	}

	public List<TrialModeObjectHeader>? GetObjectsIds(string inputPath, string outputPath, string reportsPath)
	{
		try
		{
			return GetIndex(reportsPath, inputPath, outputPath).GetHeaders().ToList();
		}
		catch
		{
			return null;
		}
	}

	public TrialModeObject GetObject(string reportsPath, string objectId, string inputPath = "", string outputPath = "")
	{
		try
		{
			return GetIndex(reportsPath, inputPath, outputPath).GetObject(objectId, TrialModePrivateKey);
		}
		catch
		{
			return new TrialModeObject
			{
				Error = "Cannot Decrypt Output. Need to run analysis again."
			};
		}
	}

	private TrialModeIndex GetIndex(string reportsPath, string inputPath, string outputPath)
	{
		if (indicesByOutputPath.TryGetValue(reportsPath, out TrialModeIndex value))
		{
			return value;
		}
		string inputPath2;
		string outputPath2 = (inputPath2 = outputPath);
		string path = Path.Combine(reportsPath, ".trial-mode-index.json");
		if (PipeName.StartsWith("scd"))
		{
			inputPath2 = inputPath;
			outputPath2 = Path.Combine(outputPath, "SnowConvert");
			path = Path.Combine(reportsPath, "SnowConvert", ".trial-mode-index.json");
		}
		List<TrialModeIndexObject> objects = JsonConvert.DeserializeObject<List<TrialModeIndexObject>>(File.ReadAllText(path), new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		});
		value = new TrialModeIndex(inputPath2, outputPath2, objects);
		indicesByOutputPath[reportsPath] = value;
		return value;
	}
}
