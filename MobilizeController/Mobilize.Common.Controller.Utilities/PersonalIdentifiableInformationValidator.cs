using System.Collections.Generic;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Product.Licensing.Manager.DTOs;

namespace Mobilize.Common.Controller.Utilities;

public static class PersonalIdentifiableInformationValidator
{
	private static readonly List<string> PersonalIdentifiableInformationFields = new List<string> { "owneremail", "ownername", "ownercompany", "owner email", "owner name", "owner company" };

	public static bool FieldIsPersonalIdentifiableInformation(string fieldName)
	{
		return PersonalIdentifiableInformationFields.Contains(fieldName.ToLower());
	}

	public static Dictionary<string, string> RemovePersonalIdentifiableInformation(Dictionary<string, string> fields)
	{
		if (fields == null)
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> field in fields)
		{
			if (!FieldIsPersonalIdentifiableInformation(field.Key))
			{
				dictionary.Add(field.Key, field.Value);
			}
		}
		return dictionary;
	}

	public static ILicenseModel AnonymizeLicenseModel(ILicenseModel licenseModel)
	{
		return new LicenseModelApiDto
		{
			GUID = licenseModel.GUID,
			AccumulatedUnits = licenseModel.AccumulatedUnits,
			UnitType = licenseModel.UnitType,
			UnitsPerSolution = licenseModel.UnitsPerSolution,
			Product = licenseModel.Product,
			OwnerCompany = string.Empty,
			OwnerEmail = string.Empty,
			OwnerName = string.Empty,
			CreatedBy = licenseModel.CreatedBy,
			NotifyDays = licenseModel.NotifyDays,
			EndDate = licenseModel.EndDate,
			ExecutionMode = licenseModel.ExecutionMode.ToString(),
			LastExecutionDate = licenseModel.LastExecutionDate,
			StartDate = licenseModel.StartDate,
			DateIssued = licenseModel.DateIssued,
			CreatedAtComputer = licenseModel.CreatedAtComputer,
			Fingerprint = licenseModel.Fingerprint,
			UnitsLimit = licenseModel.UnitsLimit,
			TimesDownloaded = licenseModel.TimesDownloaded,
			OwnerIpAddress = string.Empty,
			AvailableActivations = licenseModel.AvailableActivations
		};
	}
}
