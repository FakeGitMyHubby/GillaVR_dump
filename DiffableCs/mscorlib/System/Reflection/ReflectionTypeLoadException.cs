namespace System.Reflection;

public sealed class ReflectionTypeLoadException : SystemException, IElementReaderWriter<T>
{
	private readonly Type[] <Types>k__BackingField; //Field offset: 0x90
	private readonly Exception[] <LoaderExceptions>k__BackingField; //Field offset: 0x98

	public Exception[] LoaderExceptions
	{
		 get { } //Length: 8
	}

	public override string Message
	{
		 get { } //Length: 8
	}

	public Type[] Types
	{
		 get { } //Length: 8
	}

	public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions) { }

	private ReflectionTypeLoadException(SerializationInfo info, StreamingContext context) { }

	private string CreateString(bool isMessage) { }

	public Exception[] get_LoaderExceptions() { }

	public override string get_Message() { }

	public Type[] get_Types() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override string ToString() { }

}

