namespace System.Net;

public class WriteStreamClosedEventArgs : EventArgs
{

	public Exception Error
	{
		 get { } //Length: 8
	}

	public WriteStreamClosedEventArgs() { }

	public Exception get_Error() { }

}

