using System;
using Newtonsoft.Json;
using Snowflake.SnowConvert.Databases.Snowflake.Models;

namespace Snowflake.SnowConvert.Jobs.Orchestrators.AiVerification.Results;

[Serializable]
public class UnavailableImageError : BaseOrchestrationError
{
	public override string Kind => "unavailable-image";

	[JsonProperty("database")]
	public required string Database { get; set; }

	[JsonProperty("schema")]
	public required string Schema { get; set; }

	[JsonProperty("imageRepository")]
	public required string ImageRepository { get; set; }

	[JsonProperty("imageName")]
	public required string ImageName { get; set; }

	[JsonProperty("imageTag")]
	public required string ImageTag { get; set; }

	public override string GenerateMessageForLog()
	{
		return $"Image \"{ImageName}:{ImageTag}\" was not available in repository {Database}.{Schema}.{ImageRepository}.";
	}

	public static UnavailableImageError FromImageIdentifier(ImageIdentifier imageIdentifier, string? internalMessage)
	{
		return new UnavailableImageError
		{
			Database = imageIdentifier.ImageRepository.Database,
			Schema = imageIdentifier.ImageRepository.Schema,
			ImageRepository = imageIdentifier.ImageRepository.Name,
			ImageName = imageIdentifier.Name,
			ImageTag = imageIdentifier.Tag,
			InternalMessage = (internalMessage ?? string.Empty)
		};
	}
}
