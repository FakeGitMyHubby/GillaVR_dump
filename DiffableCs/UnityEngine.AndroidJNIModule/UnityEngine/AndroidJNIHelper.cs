namespace UnityEngine;

[NativeConditional("PLATFORM_ANDROID")]
[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
[StaticAccessor("AndroidJNIBindingsHelpers", 2)]
[UsedByNativeCode]
public static class AndroidJNIHelper
{

	public static bool debug
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static nint Box(sbyte value) { }

	public static nint Box(bool value) { }

	public static nint Box(char value) { }

	public static nint Box(double value) { }

	public static nint Box(float value) { }

	public static nint Box(long value) { }

	public static nint Box(int value) { }

	public static nint Box(short value) { }

	private static nint Box(jvalue val, string boxedClass, string signature) { }

	public static ArrayType ConvertFromJNIArray(nint array) { }

	public static nint ConvertToJNIArray(Array array) { }

	public static nint CreateJavaProxy(AndroidJavaProxy proxy) { }

	public static nint CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	public static jvalue[] CreateJNIArgArray(object[] args) { }

	public static void CreateJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	public static void DeleteJNIArgArray(object[] args, jvalue[] jniArgs) { }

	public static void DeleteJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	public static bool get_debug() { }

	public static nint GetConstructorID(nint javaClass) { }

	public static nint GetConstructorID(nint javaClass, string signature) { }

	public static nint GetConstructorID(nint jclass, object[] args) { }

	public static nint GetFieldID(nint jclass, string fieldName, bool isStatic) { }

	public static nint GetFieldID(nint javaClass, string fieldName, string signature, bool isStatic) { }

	public static nint GetFieldID(nint javaClass, string fieldName, string signature) { }

	public static nint GetFieldID(nint javaClass, string fieldName) { }

	public static nint GetMethodID(nint jclass, string methodName, object[] args, bool isStatic) { }

	public static nint GetMethodID(nint javaClass, string methodName, string signature) { }

	public static nint GetMethodID(nint javaClass, string methodName, string signature, bool isStatic) { }

	public static nint GetMethodID(nint javaClass, string methodName) { }

	public static nint GetMethodID(nint jclass, string methodName, object[] args, bool isStatic) { }

	public static string GetSignature(object[] args) { }

	public static string GetSignature(object obj) { }

	public static string GetSignature(object[] args) { }

	private static nint GetUnboxMethod(nint obj, string methodName, string signature) { }

	public static void set_debug(bool value) { }

	public static void Unbox(nint obj, out char value) { }

	public static void Unbox(nint obj, out sbyte value) { }

	public static void Unbox(nint obj, out short value) { }

	public static void Unbox(nint obj, out int value) { }

	public static void Unbox(nint obj, out long value) { }

	public static void Unbox(nint obj, out float value) { }

	public static void Unbox(nint obj, out double value) { }

	public static void Unbox(nint obj, out bool value) { }

}

