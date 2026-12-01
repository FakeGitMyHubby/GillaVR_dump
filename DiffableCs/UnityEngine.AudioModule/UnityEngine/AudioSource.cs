namespace UnityEngine;

public sealed class AudioSource : AudioBehaviour
{

	public AudioClip clip
	{
		 get { } //Length: 92
		 set { } //Length: 4
	}

	public float dopplerLevel
	{
		 set { } //Length: 136
	}

	internal Object generatorObject
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public bool isPlaying
	{
		 get { } //Length: 120
	}

	public bool loop
	{
		 set { } //Length: 128
	}

	public float maxDistance
	{
		 set { } //Length: 136
	}

	public float minDistance
	{
		 set { } //Length: 136
	}

	public bool mute
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public AudioMixerGroup outputAudioMixerGroup
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public float pitch
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool playOnAwake
	{
		 set { } //Length: 128
	}

	public int priority
	{
		 set { } //Length: 128
	}

	public AudioRolloffMode rolloffMode
	{
		 set { } //Length: 128
	}

	public float spatialBlend
	{
		 set { } //Length: 136
	}

	public float time
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public int timeSamples
	{
		 get { } //Length: 120
	}

	public float volume
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public AudioSource() { }

	public AudioClip get_clip() { }

	internal Object get_generatorObject() { }

	private static nint get_generatorObject_Injected(nint _unity_self) { }

	public bool get_isPlaying() { }

	private static bool get_isPlaying_Injected(nint _unity_self) { }

	public bool get_mute() { }

	private static bool get_mute_Injected(nint _unity_self) { }

	public AudioMixerGroup get_outputAudioMixerGroup() { }

	private static nint get_outputAudioMixerGroup_Injected(nint _unity_self) { }

	public float get_pitch() { }

	public float get_time() { }

	private static float get_time_Injected(nint _unity_self) { }

	public int get_timeSamples() { }

	private static int get_timeSamples_Injected(nint _unity_self) { }

	public float get_volume() { }

	private static float get_volume_Injected(nint _unity_self) { }

	private static float GetPitch(AudioSource source) { }

	private static float GetPitch_Injected(nint source) { }

	public void Pause() { }

	private static void Pause_Injected(nint _unity_self) { }

	public void Play() { }

	private void Play(double delay) { }

	private static void Play_Injected(nint _unity_self, double delay) { }

	private static void PlayHelper(AudioSource source, ulong delay) { }

	private static void PlayHelper_Injected(nint source, ulong delay) { }

	public void PlayOneShot(AudioClip clip, float volumeScale) { }

	private static void PlayOneShotHelper(AudioSource source, AudioClip clip, float volumeScale) { }

	private static void PlayOneShotHelper_Injected(nint source, nint clip, float volumeScale) { }

	public void PlayScheduled(double time) { }

	public void set_clip(AudioClip value) { }

	public void set_dopplerLevel(float value) { }

	private static void set_dopplerLevel_Injected(nint _unity_self, float value) { }

	internal void set_generatorObject(Object value) { }

	private static void set_generatorObject_Injected(nint _unity_self, nint value) { }

	public void set_loop(bool value) { }

	private static void set_loop_Injected(nint _unity_self, bool value) { }

	public void set_maxDistance(float value) { }

	private static void set_maxDistance_Injected(nint _unity_self, float value) { }

	public void set_minDistance(float value) { }

	private static void set_minDistance_Injected(nint _unity_self, float value) { }

	public void set_mute(bool value) { }

	private static void set_mute_Injected(nint _unity_self, bool value) { }

	public void set_outputAudioMixerGroup(AudioMixerGroup value) { }

	private static void set_outputAudioMixerGroup_Injected(nint _unity_self, nint value) { }

	public void set_pitch(float value) { }

	public void set_playOnAwake(bool value) { }

	private static void set_playOnAwake_Injected(nint _unity_self, bool value) { }

	public void set_priority(int value) { }

	private static void set_priority_Injected(nint _unity_self, int value) { }

	public void set_rolloffMode(AudioRolloffMode value) { }

	private static void set_rolloffMode_Injected(nint _unity_self, AudioRolloffMode value) { }

	public void set_spatialBlend(float value) { }

	private static void set_spatialBlend_Injected(nint _unity_self, float value) { }

	public void set_time(float value) { }

	private static void set_time_Injected(nint _unity_self, float value) { }

	public void set_volume(float value) { }

	private static void set_volume_Injected(nint _unity_self, float value) { }

	public void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve) { }

	private static void SetCustomCurveHelper(AudioSource source, AudioSourceCurveType type, AnimationCurve curve) { }

	private static void SetCustomCurveHelper_Injected(nint source, AudioSourceCurveType type, nint curve) { }

	private static void SetPitch(AudioSource source, float pitch) { }

	private static void SetPitch_Injected(nint source, float pitch) { }

	public void Stop() { }

	private void Stop(bool stopOneShots) { }

	private static void Stop_Injected(nint _unity_self, bool stopOneShots) { }

}

