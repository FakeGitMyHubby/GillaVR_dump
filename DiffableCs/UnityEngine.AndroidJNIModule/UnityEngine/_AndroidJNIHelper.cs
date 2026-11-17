namespace UnityEngine;

[UsedByNativeCode]
internal sealed class _AndroidJNIHelper
{
	private static int FRAME_SIZE_FOR_ARRAYS; //Field offset: 0x0

	private static _AndroidJNIHelper() { }

	public _AndroidJNIHelper() { }

	public static AndroidJavaObject Box(object obj) { }

	public static ArrayType ConvertFromJNIArray(nint array) { }

	public static nint ConvertToJNIArray(Array array) { }

	public static nint CreateJavaProxy(nint player, nint delegateHandle, AndroidJavaProxy proxy) { }

	public static nint CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	public static void CreateJNIArgArray(object[] args, Span<jvalue> ret) { }

	public static void DeleteJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	public static nint GetConstructorID(nint jclass, string signature) { }

	public static nint GetConstructorID(nint jclass, object[] args) { }

	public static nint GetFieldID(nint jclass, string fieldName, string signature, bool isStatic) { }

	public static nint GetFieldID(nint jclass, string fieldName, bool isStatic) { }

	public static nint GetMethodID(nint jclass, string methodName, string signature, bool isStatic) { }

	public static nint GetMethodID(nint jclass, string methodName, object[] args, bool isStatic) { }

	public static nint GetMethodID(nint jclass, string methodName, object[] args, bool isStatic) { }

	private static nint GetMethodIDFallback(nint jclass, string methodName, string signature, bool isStatic) { }

	public static string GetSignature(object obj) { }

	public static string GetSignature(object[] args) { }

	public static string GetSignature(object[] args) { }

	[RequiredByNativeCode]
	public static nint InvokeJavaProxyMethod(AndroidJavaProxy proxy, nint jmethodName, nint jargs) { }

	public static object Unbox(AndroidJavaObject obj) { }

	public static object UnboxArray(AndroidJavaObject obj) { }

}

