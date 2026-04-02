using System;
using System.Threading.Tasks;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Product.Licensing.Manager.DTOs;

namespace Mobilize.Common.Controller.Interfaces;

public interface IIsolatedCodeProcessor : ICodeProcessor, ICodeProcessorProduct, ICodeProcessorWorker, IAsyncDisposable
{
	LicenseSettings LicenseSettings { get; }

	bool Disposed { get; }

	Guid ExecutionId { get; set; }

	Task StartConnection();

	Task<bool> Disconnect(bool isCancelling = false);
}
