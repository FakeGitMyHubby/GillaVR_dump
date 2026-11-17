namespace System.Runtime.InteropServices;

public class ExternalException : SystemException
{

	public virtual int ErrorCode
	{
		 get { } //Length: 8
	}

	public ExternalException() { }

	public ExternalException(string message) { }

	public ExternalException(string message, Exception inner) { }

	public ExternalException(string message, int errorCode) { }

	protected ExternalException(SerializationInfo info, StreamingContext context) { }

	public virtual int get_ErrorCode() { }

	public override string ToString() { }

}

