namespace UnityEngine;

[RequireComponent(typeof(AudioBehaviour))]
public sealed class AudioLowPassFilter : Behaviour
{

	public float cutoffFrequency
	{
		 set { } //Length: 136
	}

	public AudioLowPassFilter() { }

	public void set_cutoffFrequency(float value) { }

	private static void set_cutoffFrequency_Injected(nint _unity_self, float value) { }

}

