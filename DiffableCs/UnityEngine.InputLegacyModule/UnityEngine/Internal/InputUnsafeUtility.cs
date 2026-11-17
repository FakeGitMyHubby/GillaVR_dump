namespace UnityEngine.Internal;

[NativeHeader("Runtime/Input/InputBindings.h")]
internal static class InputUnsafeUtility
{

	[NativeMethod(ThrowsException = True)]
	internal static float GetAxis(string axisName) { }

	[NativeMethod(ThrowsException = True)]
	internal static float GetAxis__Unmanaged(byte* axisName, int axisNameLen) { }

	private static float GetAxis_Injected(ref ManagedSpanWrapper axisName) { }

	[NativeMethod(ThrowsException = True)]
	internal static float GetAxisRaw(string axisName) { }

	[NativeMethod(ThrowsException = True)]
	internal static float GetAxisRaw__Unmanaged(byte* axisName, int axisNameLen) { }

	private static float GetAxisRaw_Injected(ref ManagedSpanWrapper axisName) { }

	[NativeMethod(ThrowsException = True)]
	internal static bool GetButton__Unmanaged(byte* buttonName, int buttonNameLen) { }

	[NativeMethod(ThrowsException = True)]
	internal static bool GetButtonDown(string buttonName) { }

	[NativeMethod(ThrowsException = True)]
	internal static byte GetButtonDown__Unmanaged(byte* buttonName, int buttonNameLen) { }

	private static bool GetButtonDown_Injected(ref ManagedSpanWrapper buttonName) { }

	[NativeMethod(ThrowsException = True)]
	internal static bool GetButtonUp__Unmanaged(byte* buttonName, int buttonNameLen) { }

	[NativeMethod(ThrowsException = True)]
	internal static bool GetKeyDownString__Unmanaged(byte* name, int nameLen) { }

	[NativeMethod(ThrowsException = True)]
	internal static bool GetKeyString__Unmanaged(byte* name, int nameLen) { }

	[NativeMethod(ThrowsException = True)]
	internal static bool GetKeyUpString__Unmanaged(byte* name, int nameLen) { }

}

