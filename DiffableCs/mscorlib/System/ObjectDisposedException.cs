namespace System;

public class ObjectDisposedException : InvalidOperationException
{
	private string _objectName; //Field offset: 0x90

	public override string Message
	{
		 get { } //Length: 180
	}

	public string ObjectName
	{
		 get { } //Length: 36
	}

	private ObjectDisposedException() { }

	public ObjectDisposedException(string objectName) { }

	public ObjectDisposedException(string objectName, string message) { }

	protected ObjectDisposedException(SerializationInfo info, StreamingContext context) { }

	public override string get_Message() { }

	public string get_ObjectName() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

