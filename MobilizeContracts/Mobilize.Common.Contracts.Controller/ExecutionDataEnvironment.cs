using System;

namespace Mobilize.Common.Contracts.Controller;

public class ExecutionDataEnvironment
{
	public Guid SessionId { get; set; }

	public string EntryAssemblyName { get; set; }

	public string EntryAssemblyVersion { get; set; }

	public string OS { get; set; }

	public string OSVersion { get; set; }

	public string ControllerVersion { get; set; }
}
