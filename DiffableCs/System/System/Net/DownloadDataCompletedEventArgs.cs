namespace System.Net;

public class DownloadDataCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result; //Field offset: 0x28

	public byte[] Result
	{
		 get { } //Length: 28
	}

	internal DownloadDataCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal DownloadDataCompletedEventArgs() { }

	public byte[] get_Result() { }

}

