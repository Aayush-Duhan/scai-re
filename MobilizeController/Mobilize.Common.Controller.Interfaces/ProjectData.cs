namespace Mobilize.Common.Controller.Interfaces;

public class ProjectData
{
	public string OwnerEmail { get; set; }

	public string OwnerCompany { get; set; }

	public string ProjectName { get; set; }

	public ProjectData(string ownerEmail, string ownerCompany, string projectName)
	{
		OwnerCompany = ownerCompany;
		OwnerEmail = ownerEmail;
		ProjectName = projectName;
	}
}
