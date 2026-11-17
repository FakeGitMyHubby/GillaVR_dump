namespace System.Net;

public class UploadFileCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result; //Field offset: 0x28

	public byte[] Result
	{
		 get { } //Length: 28
	}

	internal UploadFileCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal UploadFileCompletedEventArgs() { }

	public byte[] get_Result() { }

}

