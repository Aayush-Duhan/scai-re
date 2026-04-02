using System;
using System.Collections.Generic;

namespace Mobilize.Common.Controller.Model;

[Serializable]
public class ProductSettings
{
	public string Name { get; set; }

	public IEnumerable<string> SupportedExtensions { get; set; }
}
