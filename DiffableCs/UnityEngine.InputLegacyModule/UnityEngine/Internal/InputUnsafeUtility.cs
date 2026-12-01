namespace UnityEngine.Internal;

internal static class InputUnsafeUtility
{

	internal static float GetAxis(string axisName) { }

	internal static float GetAxis__Unmanaged(byte* axisName, int axisNameLen) { }

	private static float GetAxis_Injected(ref ManagedSpanWrapper axisName) { }

	internal static float GetAxisRaw(string axisName) { }

	internal static float GetAxisRaw__Unmanaged(byte* axisName, int axisNameLen) { }

	private static float GetAxisRaw_Injected(ref ManagedSpanWrapper axisName) { }

	internal static bool GetButton__Unmanaged(byte* buttonName, int buttonNameLen) { }

	internal static bool GetButtonDown(string buttonName) { }

	internal static byte GetButtonDown__Unmanaged(byte* buttonName, int buttonNameLen) { }

	private static bool GetButtonDown_Injected(ref ManagedSpanWrapper buttonName) { }

	internal static bool GetButtonUp__Unmanaged(byte* buttonName, int buttonNameLen) { }

	internal static bool GetKeyDownString__Unmanaged(byte* name, int nameLen) { }

	internal static bool GetKeyString__Unmanaged(byte* name, int nameLen) { }

	internal static bool GetKeyUpString__Unmanaged(byte* name, int nameLen) { }

}

