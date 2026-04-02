using System;
using System.Threading.Tasks;
using Amazon;
using Amazon.RedshiftServerless;
using Amazon.RedshiftServerless.Model;
using Amazon.Runtime;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class RedshiftIamServerlessCredentials : BaseRedshiftCredentials
{
	public override RedshiftAuthMethod AuthMethod => RedshiftAuthMethod.IamServerless;

	public required string Workgroup { get; set; }

	public required string Database { get; set; }

	public required string Region { get; set; }

	public required string AccessKeyId { get; set; }

	[Secret]
	public required string SecretAccessKey { get; set; }

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["auth_method"] = RedshiftAuthMethod.IamServerless.GetEnumMemberValue();
		tomlTable["workgroup"] = Workgroup;
		tomlTable["database"] = Database;
		tomlTable["region"] = Region;
		tomlTable["access_key_id"] = AccessKeyId;
		tomlTable["secret_access_key"] = SecretAccessKey;
		return tomlTable;
	}

	public async Task<(string Host, int Port, string DbUser, string DbPassword)> ResolveEndpointAndCredentialsAsync()
	{
		_ = 1;
		try
		{
			(BasicAWSCredentials credentials, RegionEndpoint endpoint) tuple = CreateAwsCredentials(AccessKeyId, SecretAccessKey, Region);
			BasicAWSCredentials item = tuple.credentials;
			RegionEndpoint item2 = tuple.endpoint;
			AmazonRedshiftServerlessConfig clientConfig = new AmazonRedshiftServerlessConfig
			{
				Timeout = TimeSpan.FromSeconds(GetTimeoutSeconds()),
				RegionEndpoint = item2
			};
			using AmazonRedshiftServerlessClient serverlessClient = new AmazonRedshiftServerlessClient(item, clientConfig);
			Workgroup workgroup = (await serverlessClient.GetWorkgroupAsync(new GetWorkgroupRequest
			{
				WorkgroupName = Workgroup
			})).Workgroup;
			if (workgroup?.Endpoint == null)
			{
				throw new InvalidOperationException("Workgroup endpoint not available for Workgroup '" + Workgroup + "'. The workgroup may not be active or may not exist.");
			}
			if (string.IsNullOrEmpty(workgroup.Endpoint.Address) || !workgroup.Endpoint.Port.HasValue)
			{
				throw new InvalidOperationException($"Workgroup endpoint is incomplete for Workgroup '{Workgroup}'. Address: '{workgroup.Endpoint.Address}', Port: '{workgroup.Endpoint.Port}'.");
			}
			GetCredentialsResponse getCredentialsResponse = await serverlessClient.GetCredentialsAsync(new GetCredentialsRequest
			{
				WorkgroupName = Workgroup,
				DbName = Database
			});
			if (string.IsNullOrEmpty(getCredentialsResponse.DbUser) || string.IsNullOrEmpty(getCredentialsResponse.DbPassword))
			{
				throw new InvalidOperationException("Failed to retrieve temporary Redshift Serverless credentials from AWS. Verify that the IAM user has 'redshift-serverless:GetCredentials' permission.");
			}
			return (Host: workgroup.Endpoint.Address, Port: workgroup.Endpoint.Port.Value, DbUser: getCredentialsResponse.DbUser, DbPassword: getCredentialsResponse.DbPassword);
		}
		catch (InvalidOperationException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw ProcessAwsException(ex2);
		}
		InvalidOperationException ProcessAwsException(Exception ex3)
		{
			if (ex3 is ResourceNotFoundException)
			{
				return new InvalidOperationException("Redshift Serverless workgroup '" + Workgroup + "' not found. Verify the workgroup name is correct.", ex3);
			}
			if (ex3 is AmazonRedshiftServerlessException { ErrorCode: var errorCode })
			{
				if (errorCode == "AccessDenied" || errorCode == "UnauthorizedOperation")
				{
					return new InvalidOperationException("Insufficient IAM permissions to access workgroup '" + Workgroup + "'. Required permissions: 'redshift-serverless:GetWorkgroup', 'redshift-serverless:GetCredentials'.", ex3);
				}
				return new InvalidOperationException("AWS Redshift Serverless API error while resolving credentials: " + ex3.Message, ex3);
			}
			if (ex3 is AmazonServiceException ex5)
			{
				return new InvalidOperationException($"AWS service error: {ex5.Message}. Error Code: {ex5.ErrorCode}, Status Code: {ex5.StatusCode}", ex3);
			}
			return new InvalidOperationException("Unexpected error resolving Redshift Serverless IAM credentials: " + ex3.Message, ex3);
		}
	}

	public override async Task<string> ToConnectionString()
	{
		var (host, port, username, password) = await ResolveEndpointAndCredentialsAsync();
		return BaseRedshiftCredentials.BuildRedshiftIamConnectionString(host, port, Database, username, password);
	}
}
