namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/AudioReverbZone.h")]
[RequireComponent(typeof(Transform))]
public sealed class AudioReverbZone : Behaviour
{

	public float decayHFRatio
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float decayTime
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float density
	{
		 set { } //Length: 136
	}

	public float diffusion
	{
		 set { } //Length: 136
	}

	public float HFReference
	{
		 set { } //Length: 136
	}

	public float LFReference
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float maxDistance
	{
		 set { } //Length: 136
	}

	public float minDistance
	{
		 set { } //Length: 136
	}

	public int reflections
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public float reflectionsDelay
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public int reverb
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public float reverbDelay
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public AudioReverbPreset reverbPreset
	{
		 set { } //Length: 128
	}

	public int room
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int roomHF
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public AudioReverbZone() { }

	public float get_decayHFRatio() { }

	private static float get_decayHFRatio_Injected(nint _unity_self) { }

	public float get_decayTime() { }

	private static float get_decayTime_Injected(nint _unity_self) { }

	public float get_LFReference() { }

	private static float get_LFReference_Injected(nint _unity_self) { }

	public int get_reflections() { }

	private static int get_reflections_Injected(nint _unity_self) { }

	public float get_reflectionsDelay() { }

	private static float get_reflectionsDelay_Injected(nint _unity_self) { }

	public int get_reverb() { }

	private static int get_reverb_Injected(nint _unity_self) { }

	public float get_reverbDelay() { }

	private static float get_reverbDelay_Injected(nint _unity_self) { }

	public int get_room() { }

	private static int get_room_Injected(nint _unity_self) { }

	public int get_roomHF() { }

	private static int get_roomHF_Injected(nint _unity_self) { }

	public void set_decayHFRatio(float value) { }

	private static void set_decayHFRatio_Injected(nint _unity_self, float value) { }

	public void set_decayTime(float value) { }

	private static void set_decayTime_Injected(nint _unity_self, float value) { }

	public void set_density(float value) { }

	private static void set_density_Injected(nint _unity_self, float value) { }

	public void set_diffusion(float value) { }

	private static void set_diffusion_Injected(nint _unity_self, float value) { }

	public void set_HFReference(float value) { }

	private static void set_HFReference_Injected(nint _unity_self, float value) { }

	public void set_LFReference(float value) { }

	private static void set_LFReference_Injected(nint _unity_self, float value) { }

	public void set_maxDistance(float value) { }

	private static void set_maxDistance_Injected(nint _unity_self, float value) { }

	public void set_minDistance(float value) { }

	private static void set_minDistance_Injected(nint _unity_self, float value) { }

	public void set_reflections(int value) { }

	private static void set_reflections_Injected(nint _unity_self, int value) { }

	public void set_reflectionsDelay(float value) { }

	private static void set_reflectionsDelay_Injected(nint _unity_self, float value) { }

	public void set_reverb(int value) { }

	private static void set_reverb_Injected(nint _unity_self, int value) { }

	public void set_reverbDelay(float value) { }

	private static void set_reverbDelay_Injected(nint _unity_self, float value) { }

	public void set_reverbPreset(AudioReverbPreset value) { }

	private static void set_reverbPreset_Injected(nint _unity_self, AudioReverbPreset value) { }

	public void set_room(int value) { }

	private static void set_room_Injected(nint _unity_self, int value) { }

	public void set_roomHF(int value) { }

	private static void set_roomHF_Injected(nint _unity_self, int value) { }

}

