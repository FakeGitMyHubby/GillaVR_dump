namespace UnityEngine.Bindings;

internal class IntPtrObjectMarshalling
{

	internal static object CreateDefault(nint type, out nint nativePointer) { }

	internal static object CreateFromNative(nint typePtr, nint ptr) { }

	internal static nint GetIntPtr(object obj) { }

	internal static void SetIntPtr(object obj, nint ptr) { }

}

