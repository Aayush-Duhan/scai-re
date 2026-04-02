using System;
using System.Threading.Tasks;

namespace Snowflake.DataMigrator.Core.PreMigration;

public abstract class PreMigrationHandler : IPreMigrationHandler
{
	public string Name { get; init; }

	public string? Error { get; private set; }

	public PreMigrationHandlerStatus Status { get; private set; }

	protected PreMigrationHandler(string name)
	{
		Name = name ?? throw new ArgumentNullException("name");
		Status = PreMigrationHandlerStatus.NotStarted;
	}

	protected void UpdateStatus(PreMigrationHandlerStatus newStatus, string? error = null)
	{
		Status = newStatus;
		Error = error;
	}

	public abstract Task RunAsync();
}
