namespace UnityEngine;

[NativeHeader("Runtime/Utilities/CopyPaste.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
internal class StytemCopyBuffer
{

	public static string systemCopyBuffer
	{
		[FreeFunction("GetCopyBuffer")]
		 get { } //Length: 244
		[FreeFunction("SetCopyBuffer")]
		 set { } //Length: 464
	}

	[FreeFunction("GetCopyBuffer")]
	public static string get_systemCopyBuffer() { }

	private static void get_systemCopyBuffer_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("SetCopyBuffer")]
	public static void set_systemCopyBuffer(string value) { }

	private static void set_systemCopyBuffer_Injected(ref ManagedSpanWrapper value) { }

}

