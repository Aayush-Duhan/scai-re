using Snowflake.AiVerification.Models;

namespace Snowflake.AiVerification.Spcs;

public readonly struct ImageIdentifier
{
	public SnowflakeIdentifier ImageRepository => _003CimageRepository_003EP;

	public string Name => _003Cname_003EP;

	public string Tag => _003Ctag_003EP;

	public string ImagePathWithoutTag => $"/{ImageRepository.Database}/{ImageRepository.Schema}/{ImageRepository.Name}/{Name}";

	public string ImagePath => ImagePathWithoutTag + ":" + Tag;

	public ImageIdentifier(SnowflakeIdentifier imageRepository, string name, string tag)
	{
		_003CimageRepository_003EP = imageRepository;
		_003Cname_003EP = name;
		_003Ctag_003EP = tag;
	}
}
