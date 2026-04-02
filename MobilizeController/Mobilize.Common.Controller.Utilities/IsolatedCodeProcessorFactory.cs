using System;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Product.Licensing.Manager.DTOs;

namespace Mobilize.Common.Controller.Utilities;

public class IsolatedCodeProcessorFactory
{
	private readonly Func<ExecutionMode, IIsolatedCodeProcessor> initializer;

	public string Name { get; }

	public LicenseSettings LicenseSettings { get; }

	public IsolatedCodeProcessorFactory(string name, LicenseSettings licenseSettings, Func<ExecutionMode, IIsolatedCodeProcessor> initializer)
	{
		Name = name;
		LicenseSettings = licenseSettings;
		this.initializer = initializer;
	}

	public IIsolatedCodeProcessor Initialize(ExecutionMode executionMode)
	{
		return initializer(executionMode);
	}
}
