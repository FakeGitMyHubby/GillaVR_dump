namespace UnityEngine.Audio;

public class AudioMixer : Object
{

	public AudioMixerGroup[] FindMatchingGroups(string subPath) { }

	private static AudioMixerGroup[] FindMatchingGroups_Injected(nint _unity_self, ref ManagedSpanWrapper subPath) { }

	public bool SetFloat(string name, float value) { }

	private static bool SetFloat_Injected(nint _unity_self, ref ManagedSpanWrapper name, float value) { }

}

