namespace System.Net;

public class UploadValuesCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result; //Field offset: 0x28

	public byte[] Result
	{
		 get { } //Length: 28
	}

	internal UploadValuesCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal UploadValuesCompletedEventArgs() { }

	public byte[] get_Result() { }

}

