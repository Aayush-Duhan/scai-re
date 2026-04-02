using System;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.Redshift;
using Amazon.Redshift.Model;
using Amazon.Runtime;
using Tomlyn.Model;

namespace Snowflake.SnowConvert.Jobs.Services.Credentials.Models;

public class RedshiftIamProvisionedClusterCredentials : BaseRedshiftCredentials
{
	public override RedshiftAuthMethod AuthMethod => RedshiftAuthMethod.IamProvisionedCluster;

	public required string ClusterId { get; set; }

	public required string Database { get; set; }

	public required string Region { get; set; }

	public required string AccessKeyId { get; set; }

	[Secret]
	public required string SecretAccessKey { get; set; }

	public override TomlTable ToToml()
	{
		TomlTable tomlTable = BuildBaseToml();
		tomlTable["auth_method"] = RedshiftAuthMethod.IamProvisionedCluster.GetEnumMemberValue();
		tomlTable["cluster_id"] = ClusterId;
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
			AmazonRedshiftConfig clientConfig = new AmazonRedshiftConfig
			{
				Timeout = TimeSpan.FromSeconds(GetTimeoutSeconds()),
				RegionEndpoint = item2
			};
			using AmazonRedshiftClient redshiftClient = new AmazonRedshiftClient(item, clientConfig);
			Cluster cluster = (await redshiftClient.DescribeClustersAsync(new DescribeClustersRequest
			{
				ClusterIdentifier = ClusterId
			})).Clusters?.FirstOrDefault();
			if (cluster?.Endpoint == null)
			{
				throw new InvalidOperationException($"Cluster endpoint not available for ClusterId '{ClusterId}'. The cluster may not be running or may not exist in region '{Region}'.");
			}
			if (string.IsNullOrEmpty(cluster.Endpoint.Address) || !cluster.Endpoint.Port.HasValue)
			{
				throw new InvalidOperationException($"Cluster endpoint is incomplete for ClusterId '{ClusterId}'. Address: '{cluster.Endpoint.Address}', Port: '{cluster.Endpoint.Port}'.");
			}
			GetClusterCredentialsResponse getClusterCredentialsResponse = await redshiftClient.GetClusterCredentialsAsync(new GetClusterCredentialsRequest
			{
				ClusterIdentifier = ClusterId,
				DbUser = base.Username,
				DbName = Database
			});
			if (string.IsNullOrEmpty(getClusterCredentialsResponse.DbUser) || string.IsNullOrEmpty(getClusterCredentialsResponse.DbPassword))
			{
				throw new InvalidOperationException("Failed to retrieve temporary Redshift credentials from AWS. Verify that the IAM user has 'redshift:GetClusterCredentials' permission.");
			}
			return (Host: cluster.Endpoint.Address, Port: cluster.Endpoint.Port.Value, DbUser: getClusterCredentialsResponse.DbUser, DbPassword: getClusterCredentialsResponse.DbPassword);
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
			if (ex3 is ClusterNotFoundException)
			{
				return new InvalidOperationException($"Redshift cluster '{ClusterId}' not found in region '{Region}'. Verify the cluster ID and region are correct.", ex3);
			}
			if (ex3 is AmazonRedshiftException { ErrorCode: var errorCode })
			{
				if (errorCode == "AccessDenied" || errorCode == "UnauthorizedOperation")
				{
					return new InvalidOperationException("Insufficient IAM permissions to access cluster '" + ClusterId + "'. Required permissions: 'redshift:DescribeClusters', 'redshift:GetClusterCredentials'.", ex3);
				}
				return new InvalidOperationException("AWS Redshift API error while resolving credentials: " + ex3.Message, ex3);
			}
			if (ex3 is AmazonServiceException ex5)
			{
				return new InvalidOperationException($"AWS service error: {ex5.Message}. Error Code: {ex5.ErrorCode}, Status Code: {ex5.StatusCode}", ex3);
			}
			return new InvalidOperationException("Unexpected error resolving Redshift IAM credentials: " + ex3.Message, ex3);
		}
	}

	public override async Task<string> ToConnectionString()
	{
		var (host, port, username, password) = await ResolveEndpointAndCredentialsAsync();
		return BaseRedshiftCredentials.BuildRedshiftIamConnectionString(host, port, Database, username, password);
	}
}
