namespace UnityEngine;

[NativeHeader("Runtime/Scripting/TextAsset.h")]
public class TextAsset : Object
{
	internal enum CreateOptions : int
	{
		None = null,
		CreateNativeObject = null,
	}

	private class ObjectWrapper
	{
		public byte Data; //Field offset: 0x10

	}


	public byte[] bytes
	{
		 get { } //Length: 112
	}

	public string text
	{
		 get { } //Length: 60
	}

	public TextAsset() { }

	internal TextAsset(CreateOptions options, string text) { }

	internal static string DecodeString(byte[] bytes) { }

	public byte[] get_bytes() { }

	private static byte[] get_bytes_Injected(nint _unity_self) { }

	public string get_text() { }

	public NativeArray<T> GetData() { }

	private nint GetDataPtr() { }

	private static nint GetDataPtr_Injected(nint _unity_self) { }

	private long GetDataSize() { }

	private static long GetDataSize_Injected(nint _unity_self) { }

	private static void Internal_CreateInstance(TextAsset self, string text) { }

	private static void Internal_CreateInstance_Injected(TextAsset self, ref ManagedSpanWrapper text) { }

	public override string ToString() { }

}

