using System;

namespace Snowflake.SnowConvertDesktop.Common.Utils;

[Serializable]
public class CodeProcessorMessage
{
	public string Tag { get; set; }

	public object? Payload { get; set; }

	public CodeProcessorMessage()
	{
	}

	public CodeProcessorMessage(string tag)
	{
		Tag = tag;
	}

	public CodeProcessorMessage(string tag, object payload)
	{
		Tag = tag;
		Payload = payload;
	}
}
