namespace System.Net;

public class UploadDataCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result; //Field offset: 0x28

	public byte[] Result
	{
		 get { } //Length: 28
	}

	internal UploadDataCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal UploadDataCompletedEventArgs() { }

	public byte[] get_Result() { }

}

