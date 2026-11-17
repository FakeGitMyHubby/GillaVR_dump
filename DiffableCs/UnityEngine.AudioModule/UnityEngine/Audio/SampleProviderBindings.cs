namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/SampleProvider/ScriptBindings/SampleProvider.bindings.h")]
internal static class SampleProviderBindings
{

	[NativeMethod(Name = "audio::CreateSampleProviderGeneratorHeader", IsFreeFunction = True, ThrowsException = True)]
	internal static void* CreateGeneratorHeader(AudioClip audioClip, void* resourceHeader, AudioConfiguration* nestedConfiguration) { }

	private static void* CreateGeneratorHeader_Injected(nint audioClip, void* resourceHeader, AudioConfiguration* nestedConfiguration) { }

}

