namespace UnityEngine;

[NativeHeader("Runtime/Export/Logging/UnityLogWriter.bindings.h")]
internal class UnityLogWriter : TextWriter
{

	public override Encoding Encoding
	{
		 get { } //Length: 8
	}

	public UnityLogWriter() { }

	public override Encoding get_Encoding() { }

	public static void Init() { }

	public override void Write(char value) { }

	public override void Write(string s) { }

	public override void Write(char[] buffer, int index, int count) { }

	public static void WriteStringToUnityLog(string s) { }

	[FreeFunction(IsThreadSafe = True)]
	private static void WriteStringToUnityLogImpl(string s) { }

	private static void WriteStringToUnityLogImpl_Injected(ref ManagedSpanWrapper s) { }

}

