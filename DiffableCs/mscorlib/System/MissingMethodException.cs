namespace System;

public class MissingMethodException : MissingMemberException
{

	public override string Message
	{
		 get { } //Length: 232
	}

	public MissingMethodException() { }

	public MissingMethodException(string message) { }

	public MissingMethodException(string className, string methodName) { }

	protected MissingMethodException(SerializationInfo info, StreamingContext context) { }

	public override string get_Message() { }

}

