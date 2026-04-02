using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Fingerprint;
using Mobilize.Common.Contracts.Licensing;

namespace Mobilize.Common.Controller.Licensing;

[ExcludeFromCodeCoverage]
public class NullLicenseModel : ILicenseModel
{
	public long AccumulatedUnits => 0L;

	public string UnitType => string.Empty;

	public int UnitsPerSolution => 0;

	public string GUID => string.Empty;

	public string Product => string.Empty;

	public string OwnerCompany => string.Empty;

	public string OwnerName => string.Empty;

	public string OwnerEmail => string.Empty;

	public string CreatedBy => string.Empty;

	public string CreatedAtComputer => string.Empty;

	public int NotifyDays => 0;

	public DateTime EndDate => DateTime.Now;

	public DateTime StartDate => DateTime.Now;

	public DateTime LastExecutionDate => DateTime.Now;

	public DateTime DateIssued => DateTime.Now;

	public ExecutionMode ExecutionMode => ExecutionMode.Assessment;

	public IFingerprint Fingerprint => null;

	public ISet<string> AllowedCustomFeatures => new HashSet<string>();

	public int UnitsLimit => 0;

	public int TimesDownloaded => 0;

	public ISet<string> Products => new HashSet<string>();

	public string OwnerIpAddress => string.Empty;

	public int AvailableActivations => 0;
}
