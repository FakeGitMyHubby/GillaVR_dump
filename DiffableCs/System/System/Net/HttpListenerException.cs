namespace System.Net;

public class HttpListenerException : Win32Exception
{

	public override int ErrorCode
	{
		 get { } //Length: 8
	}

	public HttpListenerException() { }

	public HttpListenerException(int errorCode) { }

	public HttpListenerException(int errorCode, string message) { }

	protected HttpListenerException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override int get_ErrorCode() { }

}

