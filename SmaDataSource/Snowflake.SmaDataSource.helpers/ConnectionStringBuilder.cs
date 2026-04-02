using System.Text;
using Snowflake.SmaDataSource.interfaces;
using Snowflake.SmaDataSource.models;

namespace Snowflake.SmaDataSource.helpers;

public class ConnectionStringBuilder
{
	private readonly StringBuilder stringBuilder = new StringBuilder();

	public ConnectionStringBuilder Add(string key, string? value, string? overrideKey = null)
	{
		if (value != null)
		{
			StringBuilder stringBuilder = this.stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder);
			handler.AppendFormatted(overrideKey ?? key);
			handler.AppendLiteral("=");
			handler.AppendFormatted(value);
			handler.AppendLiteral(";");
			stringBuilder.Append(ref handler);
		}
		return this;
	}

	public ConnectionStringBuilder AddAuthentication(ICredentials credentials)
	{
		if (!(credentials is Credentials { AuthenticationType: not null } credentials2))
		{
			return this;
		}
		switch (credentials2.AuthenticationType)
		{
		case "Password":
			Add("password", credentials2.Password);
			break;
		case "OAuth":
			Add("pat", credentials2.Pat, "token");
			break;
		case "PAT":
			Add("password", credentials2.Pat);
			break;
		case "SSO":
			Add("authenticator", "externalbrowser");
			break;
		}
		return this;
	}

	public override string ToString()
	{
		return stringBuilder.ToString();
	}
}
