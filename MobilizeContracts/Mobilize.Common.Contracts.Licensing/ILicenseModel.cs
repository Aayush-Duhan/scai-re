using System;
using System.Collections.Generic;
using Mobilize.Common.Contracts.CodeProcessor;
using Mobilize.Common.Contracts.Fingerprint;

namespace Mobilize.Common.Contracts.Licensing;

public interface ILicenseModel
{
	long AccumulatedUnits { get; }

	string UnitType { get; }

	int UnitsPerSolution { get; }

	string GUID { get; }

	string Product { get; }

	ISet<string> Products { get; }

	string OwnerCompany { get; }

	string OwnerName { get; }

	string OwnerEmail { get; }

	string CreatedBy { get; }

	string CreatedAtComputer { get; }

	int NotifyDays { get; }

	DateTime EndDate { get; }

	DateTime StartDate { get; }

	DateTime LastExecutionDate { get; }

	DateTime DateIssued { get; }

	IFingerprint? Fingerprint { get; }

	ExecutionMode ExecutionMode { get; }

	string OwnerIpAddress { get; }

	int UnitsLimit { get; }

	ISet<string> AllowedCustomFeatures { get; }

	int AvailableActivations { get; }

	int TimesDownloaded { get; }
}
