namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptBindings/ScriptableProcessor.bindings.h")]
internal static class ScriptableProcessorBindings
{

	public static bool CheckProcessorExists(Handle handle, ControlHeader* control) { }

	[NativeMethod(Name = "audio::CheckProcessorExists", IsFreeFunction = True)]
	private static bool CheckProcessorExistsInternal(Handle handle, void* control) { }

	private static bool CheckProcessorExistsInternal_Injected(in Handle handle, void* control) { }

}

