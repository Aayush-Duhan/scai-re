using System.Collections.Generic;
using System.Linq;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvert.Results;

namespace Snowflake.SnowConvert.Jobs.Infrastructure.Common.Models;

public class SnowflakeConnectionRequirements
{
	public Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>> RequiredFieldsByAuthMethod { get; init; } = new Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>>();

	public bool IsRequired { get; init; } = true;

	public static SnowflakeConnectionRequirements Default
	{
		get
		{
			SnowflakeConnectionRequirements snowflakeConnectionRequirements = new SnowflakeConnectionRequirements();
			snowflakeConnectionRequirements.IsRequired = true;
			snowflakeConnectionRequirements.RequiredFieldsByAuthMethod = BuildRequiredFieldsByAuthMethod(new global::_003C_003Ez__ReadOnlyArray<SnowflakeAuthMethod>(new SnowflakeAuthMethod[3]
			{
				SnowflakeAuthMethod.Standard,
				SnowflakeAuthMethod.ProgrammaticAccessToken,
				SnowflakeAuthMethod.KeyPair
			}), new global::_003C_003Ez__ReadOnlyArray<SnowflakeCredentialField>(new SnowflakeCredentialField[2]
			{
				SnowflakeCredentialField.Account,
				SnowflakeCredentialField.Username
			}), DefaultAuthMethodFields());
			return snowflakeConnectionRequirements;
		}
	}

	public static SnowflakeConnectionRequirements None => new SnowflakeConnectionRequirements
	{
		IsRequired = false
	};

	public Result Validate(BaseSnowflakeCredentials? credentials, string jobType)
	{
		if (!IsRequired)
		{
			return Result.Success();
		}
		if (credentials == null)
		{
			return Result.Failure("JOB0003", ("JobType", jobType));
		}
		if (!RequiredFieldsByAuthMethod.ContainsKey(credentials.AuthMethod))
		{
			Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>>.KeyCollection keys = RequiredFieldsByAuthMethod.Keys;
			return Result.Failure(ScErrors.Jobs.UnsupportedAuthMethod(jobType, credentials.AuthMethod.GetEnumMemberValue(), string.Join(", ", keys.Select((SnowflakeAuthMethod m) => m.GetEnumMemberValue()))));
		}
		SnowflakeCredentialField snowflakeCredentialField = RequiredFieldsByAuthMethod[credentials.AuthMethod].FirstOrDefault((SnowflakeCredentialField field) => string.IsNullOrWhiteSpace(field.GetValue(credentials)));
		if (snowflakeCredentialField != null)
		{
			return Result.Failure(ScErrors.Jobs.MissingRequiredField(jobType, snowflakeCredentialField.Name));
		}
		return Result.Success();
	}

	public static Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>> DefaultAuthMethodFields()
	{
		return new Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>>
		{
			[SnowflakeAuthMethod.Standard] = new HashSet<SnowflakeCredentialField> { SnowflakeCredentialField.Password },
			[SnowflakeAuthMethod.ProgrammaticAccessToken] = new HashSet<SnowflakeCredentialField> { SnowflakeCredentialField.Pat },
			[SnowflakeAuthMethod.KeyPair] = new HashSet<SnowflakeCredentialField> { SnowflakeCredentialField.PrivateKeyPath },
			[SnowflakeAuthMethod.SingleSignOn] = new HashSet<SnowflakeCredentialField> { SnowflakeCredentialField.SsoUrl }
		};
	}

	public static Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>> BuildRequiredFieldsByAuthMethod(IEnumerable<SnowflakeAuthMethod> supportedAuthMethods, IEnumerable<SnowflakeCredentialField> baseFields, Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>>? authMethodFields = null)
	{
		HashSet<SnowflakeCredentialField> collection = new HashSet<SnowflakeCredentialField>(baseFields);
		Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>> dictionary = new Dictionary<SnowflakeAuthMethod, HashSet<SnowflakeCredentialField>>();
		foreach (SnowflakeAuthMethod supportedAuthMethod in supportedAuthMethods)
		{
			HashSet<SnowflakeCredentialField> hashSet = new HashSet<SnowflakeCredentialField>(collection);
			if (authMethodFields != null && authMethodFields.TryGetValue(supportedAuthMethod, out HashSet<SnowflakeCredentialField> value))
			{
				hashSet.UnionWith(value);
			}
			dictionary[supportedAuthMethod] = hashSet;
		}
		return dictionary;
	}
}
