namespace System;

public class ArgumentOutOfRangeException : ArgumentException
{
	private object _actualValue; //Field offset: 0x98

	public override string Message
	{
		 get { } //Length: 172
	}

	public ArgumentOutOfRangeException() { }

	public ArgumentOutOfRangeException(string paramName) { }

	public ArgumentOutOfRangeException(string paramName, string message) { }

	public ArgumentOutOfRangeException(string paramName, object actualValue, string message) { }

	protected ArgumentOutOfRangeException(SerializationInfo info, StreamingContext context) { }

	public override string get_Message() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

