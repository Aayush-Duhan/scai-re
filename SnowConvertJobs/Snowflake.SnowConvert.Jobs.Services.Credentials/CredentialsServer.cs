using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Mobilize.Common.ElectronCGIAdapter;
using Newtonsoft.Json.Linq;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Jobs.Services.Credentials.Models;
using Snowflake.SnowConvertDesktop.Common.Utils;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials;

[ExcludeFromCodeCoverage]
public class CredentialsServer(ICredentialsManager credentialsManager) : ICgiServer
{
	private static class Messages
	{
		public const string GetConfigPathForDbType = "getConfigPathForDbType";

		public const string CreateOrEditCredentials = "createOrEditCredentials";

		public const string LoadCredentials = "loadCredentials";

		public const string LoadConnectionString = "loadConnectionString";

		public const string ListCredentials = "listCredentials";

		public const string TestCredentials = "testCredentials";

		public const string TestCredentialsById = "testCredentialsById";

		public const string CheckAIVerificationAvailability = "checkAIVerificationAvailability";
	}

	public string Prefix => "credentials";

	public void SubscribeConnection(IExecutionConnection connection)
	{
		SubscribeCreateOrEditCredentials(connection);
		SubscribeLoadCredentials(connection);
		SubscribeLoadConnectionString(connection);
		SubscribeListCredentials(connection);
		SubscribeTestCredentials(connection);
		SubscribeTestCredentialsById(connection);
		SubscribeCheckAIVerificationAvailability(connection);
		SubscribeGetConfigPathForDbType(connection);
	}

	private void SubscribeGetConfigPathForDbType(IExecutionConnection connection)
	{
		connection.On<DbType, string>("getConfigPathForDbType", credentialsManager.GetConfigPathForDbType);
	}

	private void SubscribeCreateOrEditCredentials(IExecutionConnection connection)
	{
		connection.OnAsync("createOrEditCredentials", delegate(JObject rawPayload)
		{
			string existingId = rawPayload.Value<string>("existingId");
			JObject jObject = rawPayload.Value<JObject>("credentials");
			string id = jObject?.Value<string>("id") ?? string.Empty;
			DbCredentialsToSave credentials = new DbCredentialsToSave
			{
				Id = id,
				Credentials = DbCredentials.DeserializeSubclass(jObject)
			};
			return credentialsManager.CreateOrEditCredentials(credentials, existingId);
		});
	}

	private void SubscribeLoadCredentials(IExecutionConnection connection)
	{
		connection.OnAsync<QualifiedCredentialsId, DbCredentials>("loadCredentials", credentialsManager.LoadCredentialsAsync);
	}

	private void SubscribeLoadConnectionString(IExecutionConnection connection)
	{
		connection.OnAsync<QualifiedCredentialsId, string>("loadConnectionString", credentialsManager.LoadConnectionStringAsync);
	}

	private void SubscribeListCredentials(IExecutionConnection connection)
	{
		connection.OnAsync("listCredentials", async delegate(DbType dbType)
		{
			List<CredentialsEntry> entries = (await credentialsManager.ListCredentialsAsync(dbType)).Select((KeyValuePair<string, DbCredentials> kv) => new CredentialsEntry
			{
				Key = kv.Key,
				Value = kv.Value
			}).ToList();
			return new CredentialsListPayload
			{
				Entries = entries
			};
		});
	}

	private void SubscribeTestCredentials(IExecutionConnection connection)
	{
		connection.OnAsync("testCredentials", delegate(JObject rawCredentials)
		{
			DbCredentials credentials = DbCredentials.DeserializeSubclass(rawCredentials);
			return credentialsManager.TestCredentialsAsync(credentials);
		});
	}

	private void SubscribeTestCredentialsById(IExecutionConnection connection)
	{
		connection.OnAsync<QualifiedCredentialsId, MaybeError<string>>("testCredentialsById", credentialsManager.TestCredentialsByIdAsync);
	}

	private void SubscribeCheckAIVerificationAvailability(IExecutionConnection connection)
	{
		connection.OnAsync("checkAIVerificationAvailability", delegate(JObject rawCredentials)
		{
			DbCredentials credentials = DbCredentials.DeserializeSubclass(rawCredentials);
			return credentialsManager.CheckAIVerificationAvailabilityAsync(credentials);
		});
	}
}
