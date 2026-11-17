namespace System.Reflection;

public sealed class ReflectionTypeLoadException : SystemException, T
{
	[CompilerGenerated]
	private readonly Type[] <Types>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly Exception[] <LoaderExceptions>k__BackingField; //Field offset: 0x98

	public Exception[] LoaderExceptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Message
	{
		 get { } //Length: 8
	}

	public Type[] Types
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions) { }

	private ReflectionTypeLoadException(SerializationInfo info, StreamingContext context) { }

	private string CreateString(bool isMessage) { }

	[CompilerGenerated]
	public Exception[] get_LoaderExceptions() { }

	public override string get_Message() { }

	[CompilerGenerated]
	public Type[] get_Types() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override string ToString() { }

}

