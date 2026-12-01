namespace UnityEngine;

public sealed class AudioSettings
{
	public delegate AudioConfigurationChangeHandler
	{

		public AudioConfigurationChangeHandler(object object, nint method) { }

		public virtual void Invoke(bool deviceWasChanged) { }

	}

	private static AudioConfigurationChangeHandler OnAudioConfigurationChanged; //Field offset: 0x0
	private static Action OnAudioSystemShuttingDown; //Field offset: 0x8
	private static Action OnAudioSystemStartedUp; //Field offset: 0x10

	public static event AudioConfigurationChangeHandler OnAudioConfigurationChanged
	{
		 add { } //Length: 184
		 remove { } //Length: 184
	}

	public static double dspTime
	{
		 get { } //Length: 40
	}

	public static int outputSampleRate
	{
		 get { } //Length: 40
	}

	public static AudioSpeakerMode speakerMode
	{
		 get { } //Length: 40
	}

	public static void add_OnAudioConfigurationChanged(AudioConfigurationChangeHandler value) { }

	public static double get_dspTime() { }

	public static int get_outputSampleRate() { }

	public static AudioSpeakerMode get_speakerMode() { }

	private static int GetSampleRate() { }

	private static AudioSpeakerMode GetSpeakerMode() { }

	internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged) { }

	internal static void InvokeOnAudioSystemShuttingDown() { }

	internal static void InvokeOnAudioSystemStartedUp() { }

	public static void remove_OnAudioConfigurationChanged(AudioConfigurationChangeHandler value) { }

	internal static bool StartAudioOutput() { }

	internal static bool StopAudioOutput() { }

}

