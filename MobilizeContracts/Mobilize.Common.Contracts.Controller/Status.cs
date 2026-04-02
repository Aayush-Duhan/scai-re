namespace Mobilize.Common.Contracts.Controller;

public class Status
{
	public bool Successful { get; }

	public IError Error { get; }

	public string Message
	{
		get
		{
			if (Error == null)
			{
				return "Success";
			}
			return Error.Message;
		}
	}

	public Status(IError error)
	{
		Successful = error == null;
		Error = error;
	}

	public static Status CreateSuccessfulValidationStatus()
	{
		return new Status(null);
	}
}
