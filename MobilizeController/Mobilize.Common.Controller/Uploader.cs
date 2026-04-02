using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Threading;
using Mobilize.Common.Controller.Interfaces;
using Mobilize.Common.Controller.Utilities;
using Mobilize.Common.Utils.LoggerUtils;
using Newtonsoft.Json.Linq;

namespace Mobilize.Common.Controller;

public class Uploader : IUploader
{
	private readonly string assessmentApiUri;

	private readonly IHttpClient httpClient;

	private readonly ILogger logger;

	public bool HasPermissionToUploadAssessmentData { get; set; }

	public Uploader(string assessmentApiUri, ILogger logger, IHttpClient httpClient, bool hasPermissionToUploadAssessmentData)
	{
		HasPermissionToUploadAssessmentData = hasPermissionToUploadAssessmentData;
		this.assessmentApiUri = GetUriWithBackwardsCompatibility(assessmentApiUri);
		this.httpClient = httpClient;
		this.logger = logger;
		this.httpClient.SetTimeout(Timeout.InfiniteTimeSpan);
	}

	public Uploader(string assessmentApiUri, ILogger logger, bool hasPermissionToUploadAssessmentData)
		: this(assessmentApiUri, logger, new HttpClientWrapper(), hasPermissionToUploadAssessmentData)
	{
	}

	public UploaderResult Upload(string outputPath, string productExecutionId, string productName, string productVersion, ProjectData projectData, out string reason, string licenseId = "")
	{
		if (!HasPermissionToUploadAssessmentData)
		{
			reason = "Upload was skipped";
			return UploaderResult.Skipped;
		}
		try
		{
			byte[] results = File.ReadAllBytes(ZipOutputPath(outputPath));
			HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, assessmentApiUri + "/api/Assessment/UploadAssessmentResults")
			{
				Content = PrepareUploadContent(results, productExecutionId, productName, productVersion, projectData, licenseId)
			};
			HttpResponseMessage result = httpClient.SendAsync(request).Result;
			reason = $"Request returned with status code {result.StatusCode}.";
			return (!result.IsSuccessStatusCode) ? UploaderResult.Failed : UploaderResult.Successful;
		}
		catch (Exception ex)
		{
			TryLogError(ex, "Could not upload assessment model.");
			reason = $"Could not upload assessment model. Exception: {ex}";
			return UploaderResult.Failed;
		}
	}

	private void TryLogError(Exception ex, string details)
	{
		try
		{
			logger.LogError(ex, details);
		}
		catch
		{
		}
	}

	public bool GenerateDatasets(string outputPath, string catalogName, long catalogVersion, JObject configuration, [MaybeNullWhen(false)] out string jsonResponse)
	{
		if (!HasPermissionToUploadAssessmentData)
		{
			jsonResponse = null;
			return false;
		}
		try
		{
			byte[] results = File.ReadAllBytes(ZipOutputPath(outputPath));
			string requestUri = assessmentApiUri + "/api/Assessment/GenerateDatasets";
			HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri)
			{
				Content = PrepareUploadContent(results, catalogName, catalogVersion, configuration)
			};
			HttpResponseMessage result = httpClient.SendAsync(request).Result;
			jsonResponse = result.Content.ReadAsStringAsync().Result;
			return result.IsSuccessStatusCode;
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Could not generate datasets.");
			jsonResponse = "[]";
			return false;
		}
	}

	private static string ZipOutputPath(string outputPath)
	{
		if (!Directory.Exists(outputPath))
		{
			throw new ArgumentException("The assessment model output path doesn't exists");
		}
		string text = Path.Combine(GetTempDirectory(), "AssessmentModelToUpload.zip");
		string tempDirectory = GetTempDirectory();
		try
		{
			FileSystemManager.CopyFilesRecursively(new DirectoryInfo(outputPath), new DirectoryInfo(tempDirectory));
			ZipFile.CreateFromDirectory(tempDirectory, text);
			return text;
		}
		catch (IOException innerException)
		{
			throw new InvalidOperationException("The assessment model zip file cannot be created in the Uploader", innerException);
		}
	}

	private static string GetTempDirectory()
	{
		string text;
		do
		{
			text = GetTempFileName().Replace(".tmp", string.Empty);
		}
		while (Directory.Exists(text));
		Directory.CreateDirectory(text);
		return text;
	}

	private static string GetTempFileName()
	{
		return Path.Combine(Path.GetTempPath(), DateTime.UtcNow.Ticks.ToString());
	}

	private static HttpContent PrepareUploadContent(byte[] results, string productExecutionId, string productName, string productVersion, ProjectData projectData, string licenseId = "")
	{
		MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent
		{
			{
				new StringContent(productExecutionId),
				"ProductExecutionId"
			},
			{
				new StringContent(Convert.ToBase64String(results)),
				"CompressedOutputFolder"
			},
			{
				new StringContent(productVersion),
				"ProductVersion"
			},
			{
				new StringContent(productName),
				"ProductName"
			},
			{
				new StringContent(licenseId),
				"LicenseId"
			}
		};
		if (projectData.ProjectName != null)
		{
			multipartFormDataContent.Add(new StringContent(projectData.ProjectName), "ProjectName");
		}
		if (projectData.OwnerCompany != null)
		{
			multipartFormDataContent.Add(new StringContent(projectData.OwnerCompany), "Company");
		}
		if (projectData.OwnerEmail != null)
		{
			multipartFormDataContent.Add(new StringContent(projectData.OwnerEmail), "Email");
		}
		return multipartFormDataContent;
	}

	private static HttpContent PrepareUploadContent(byte[] results, string catalogName, long catalogVersion, JObject configuration)
	{
		return new StringContent(new JObject
		{
			{
				"CompressedOutputFolder",
				Convert.ToBase64String(results)
			},
			{ "CatalogName", catalogName },
			{
				"CatalogVersion",
				catalogVersion.ToString()
			},
			{ "Configuration", configuration }
		}.ToString(), Encoding.UTF8, "application/json");
	}

	private static string GetUriWithBackwardsCompatibility(string assessmentApiUri)
	{
		if (string.IsNullOrEmpty(assessmentApiUri))
		{
			return string.Empty;
		}
		Uri uri = new Uri(assessmentApiUri);
		string text = (uri.IsDefaultPort ? string.Empty : $":{uri.Port}");
		return "https://" + uri.Host + text;
	}
}
