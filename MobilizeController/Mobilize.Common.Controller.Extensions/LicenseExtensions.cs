using System.Collections.Generic;
using System.Text;
using Mobilize.Common.Contracts.Licensing;
using Mobilize.Common.Controller.Licensing;

namespace Mobilize.Common.Controller.Extensions;

public static class LicenseExtensions
{
	public static Dictionary<string, string> GetFriendlyRestrictions(this ILicenseModel licenseModel, bool includeSensitiveInformation = false)
	{
		if (licenseModel is NullLicenseModel)
		{
			return new Dictionary<string, string>();
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (includeSensitiveInformation)
		{
			dictionary["License key"] = licenseModel.GUID;
			dictionary["Owner name"] = licenseModel.OwnerName;
			dictionary["Owner email"] = licenseModel.OwnerEmail;
			dictionary["Owner company"] = licenseModel.OwnerCompany;
		}
		else
		{
			string value;
			if (licenseModel.GUID.Length <= 4)
			{
				value = licenseModel.GUID;
			}
			else
			{
				string gUID = licenseModel.GUID;
				int length = gUID.Length;
				int num = length - 4;
				value = gUID.Substring(num, length - num);
			}
			dictionary["License key ends with"] = value;
		}
		dictionary["Start date"] = licenseModel.StartDate.ToString("yyyy/MM/dd");
		dictionary["Expiration date"] = licenseModel.EndDate.ToString("yyyy/MM/dd");
		dictionary["Execution mode"] = licenseModel.ExecutionMode.ToString();
		if (licenseModel.UnitsLimit != -1)
		{
			dictionary["Remaining units"] = licenseModel.AccumulatedUnits.ToString();
		}
		dictionary["Unit type"] = licenseModel.UnitType;
		dictionary["Created by"] = licenseModel.CreatedBy;
		if (licenseModel.UnitsLimit != -1)
		{
			dictionary["Units Limit"] = licenseModel.UnitsLimit.ToString();
		}
		dictionary["Remaining activations"] = (licenseModel.AvailableActivations - licenseModel.TimesDownloaded).ToString();
		dictionary["Products"] = string.Join(", ", licenseModel.Products);
		return dictionary;
	}

	public static string GetSummary(this ILicenseModel licenseModel)
	{
		if (licenseModel == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> friendlyRestriction in licenseModel.GetFriendlyRestrictions())
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
			handler.AppendLiteral("\n\t");
			handler.AppendFormatted(friendlyRestriction.Key);
			handler.AppendLiteral(": ");
			handler.AppendFormatted(friendlyRestriction.Value);
			stringBuilder2.Append(ref handler);
		}
		return stringBuilder.ToString();
	}
}
