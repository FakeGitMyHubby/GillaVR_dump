namespace System;

public class MissingFieldException : MissingMemberException, T
{

	public override string Message
	{
		 get { } //Length: 232
	}

	public MissingFieldException() { }

	public MissingFieldException(string message) { }

	public MissingFieldException(string className, string fieldName) { }

	protected MissingFieldException(SerializationInfo info, StreamingContext context) { }

	public override string get_Message() { }

}

