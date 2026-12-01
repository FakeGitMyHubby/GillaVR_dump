namespace UnityEngine.Audio;

internal static class SampleProviderBindings
{

	internal static void* CreateGeneratorHeader(AudioClip audioClip, void* resourceHeader, AudioConfiguration* nestedConfiguration) { }

	private static void* CreateGeneratorHeader_Injected(nint audioClip, void* resourceHeader, AudioConfiguration* nestedConfiguration) { }

}

