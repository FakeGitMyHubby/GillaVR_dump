namespace Liv.Lck;

public interface ILckResult
{

	public Nullable<LckError> Error
	{
		 get { } //Length: 0
	}

	public string Message
	{
		 get { } //Length: 0
	}

	public bool Success
	{
		 get { } //Length: 0
	}

	public Nullable<LckError> get_Error() { }

	public string get_Message() { }

	public bool get_Success() { }

}

