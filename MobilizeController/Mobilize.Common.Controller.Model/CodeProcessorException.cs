using System;

namespace Mobilize.Common.Controller.Model;

[Serializable]
public class CodeProcessorException : Exception
{
	public CodeProcessorException(string message)
		: base(message)
	{
	}
}
