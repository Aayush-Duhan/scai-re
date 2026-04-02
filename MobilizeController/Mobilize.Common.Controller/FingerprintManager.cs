using System;
using System.Collections.Generic;
using System.IO;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Fingerprint;

namespace Mobilize.Common.Controller;

public class FingerprintManager : IFingerprintManager
{
	private const string SnowConvertProjectExtension = ".snowct";

	private const string SparkSnowConvertProjectExtension = ".snowma";

	private const string DsStoreExtension = ".DS_Store";

	public Mobilize.Fingerprint.Fingerprint CreateFingerprintFromCodeDescriptor(string inputPath, CodeDescriptor codeDescriptor)
	{
		Mobilize.Fingerprint.Fingerprint fingerprint = new Mobilize.Fingerprint.Fingerprint();
		foreach (ProjectDescriptor projectDescriptor in codeDescriptor.ProjectDescriptors)
		{
			List<Tuple<string, double>> list = new List<Tuple<string, double>>();
			foreach (FileDescriptor fileDescriptor in projectDescriptor.FileDescriptors)
			{
				if (!ShouldIgnoreFile(fileDescriptor))
				{
					FileInfo fileInfo = new FileInfo(fileDescriptor.Path);
					string item = NormalizeFilePath(inputPath, fileDescriptor.Path);
					list.Add(Tuple.Create(item, (double)fileInfo.Length));
				}
			}
			fingerprint.AddProfile(new Profile(projectDescriptor.Name, list));
		}
		return fingerprint;
	}

	private static bool ShouldIgnoreFile(FileDescriptor fileDescriptor)
	{
		if (!fileDescriptor.Name.EndsWith(".snowct") && !fileDescriptor.Name.EndsWith(".snowma"))
		{
			return fileDescriptor.Name.EndsWith(".DS_Store");
		}
		return true;
	}

	private static string NormalizeFilePath(string inputPath, string filePath)
	{
		return Path.GetRelativePath(inputPath, filePath).Replace('\\', '/');
	}
}
