namespace System.ComponentModel;

public class AsyncCompletedEventArgs : EventArgs
{
	private readonly Exception error; //Field offset: 0x10
	private readonly bool cancelled; //Field offset: 0x18
	private readonly object userState; //Field offset: 0x20

	public bool Cancelled
	{
		 get { } //Length: 8
	}

	public Exception Error
	{
		 get { } //Length: 8
	}

	public object UserState
	{
		 get { } //Length: 8
	}

	public AsyncCompletedEventArgs() { }

	public AsyncCompletedEventArgs(Exception error, bool cancelled, object userState) { }

	public bool get_Cancelled() { }

	public Exception get_Error() { }

	public object get_UserState() { }

	protected void RaiseExceptionIfNecessary() { }

}

