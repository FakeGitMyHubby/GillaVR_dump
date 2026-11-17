namespace System;

public class BadImageFormatException : SystemException
{
	private string _fileName; //Field offset: 0x90
	private string _fusionLog; //Field offset: 0x98

	public override string Message
	{
		 get { } //Length: 24
	}

	public BadImageFormatException() { }

	public BadImageFormatException(string message) { }

	public BadImageFormatException(string message, Exception inner) { }

	public BadImageFormatException(string message, string fileName) { }

	protected BadImageFormatException(SerializationInfo info, StreamingContext context) { }

	public override string get_Message() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private void SetMessageField() { }

	public override string ToString() { }

}

