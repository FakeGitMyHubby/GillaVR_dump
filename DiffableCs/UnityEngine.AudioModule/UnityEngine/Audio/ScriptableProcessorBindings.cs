namespace UnityEngine.Audio;

internal static class ScriptableProcessorBindings
{

	public static bool CheckProcessorExists(Handle handle, ControlHeader* control) { }

	private static bool CheckProcessorExistsInternal(Handle handle, void* control) { }

	private static bool CheckProcessorExistsInternal_Injected(in Handle handle, void* control) { }

}

