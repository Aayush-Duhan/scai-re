using System;

namespace Mobilize.Common.Contracts.CodeProcessor;

[AttributeUsage(AttributeTargets.Assembly)]
public class CodeProcessorAttribute : Attribute
{
	public string CodeProcessorType { get; set; }

	public CodeProcessorAttribute()
		: this(string.Empty)
	{
	}

	public CodeProcessorAttribute(string codeProcesorType)
	{
		CodeProcessorType = codeProcesorType;
	}
}
