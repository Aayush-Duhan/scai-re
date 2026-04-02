using Mobilize.Common.Controller.Model;

namespace Mobilize.Common.Controller.Interfaces;

public interface IVersionInfoProvider
{
	AppVersionInfo GetVersionInfo();
}
