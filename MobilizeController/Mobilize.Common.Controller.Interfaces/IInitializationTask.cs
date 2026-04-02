using System;
using System.Threading.Tasks;

namespace Mobilize.Common.Controller.Interfaces;

public interface IInitializationTask
{
	string Name { get; }

	Task<bool> InitializeAsync(Action<string, string> resultCallback = null);
}
