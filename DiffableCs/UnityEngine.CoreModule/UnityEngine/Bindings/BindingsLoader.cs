namespace UnityEngine.Bindings;

internal static class BindingsLoader
{
	private static nint _getBindingsFunctionsForModule; //Field offset: 0x0

	[RequiredByNativeCode]
	private static void RegisterCallbackToNative(nint getBindingsFunctionsForModule) { }

}

