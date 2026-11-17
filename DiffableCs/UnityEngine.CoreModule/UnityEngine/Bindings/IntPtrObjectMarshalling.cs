namespace UnityEngine.Bindings;

internal class IntPtrObjectMarshalling
{

	[RequiredByNativeCode]
	internal static object CreateDefault(nint type, out nint nativePointer) { }

	[RequiredByNativeCode]
	internal static object CreateFromNative(nint typePtr, nint ptr) { }

	[RequiredByNativeCode]
	internal static nint GetIntPtr(object obj) { }

	[RequiredByNativeCode]
	internal static void SetIntPtr(object obj, nint ptr) { }

}

