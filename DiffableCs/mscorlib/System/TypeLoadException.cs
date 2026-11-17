namespace System;

[ComVisible(True)]
public class TypeLoadException : SystemException, T
{
	private string ClassName; //Field offset: 0x90
	private string AssemblyName; //Field offset: 0x98
	private string MessageArg; //Field offset: 0xA0
	internal int ResourceId; //Field offset: 0xA8

	public override string Message
	{
		 get { } //Length: 24
	}

	public TypeLoadException() { }

	public TypeLoadException(string message) { }

	private TypeLoadException(string className, string assemblyName) { }

	private TypeLoadException(string className, string assemblyName, string messageArg, int resourceId) { }

	protected TypeLoadException(SerializationInfo info, StreamingContext context) { }

	public override string get_Message() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private void SetMessageField() { }

}

