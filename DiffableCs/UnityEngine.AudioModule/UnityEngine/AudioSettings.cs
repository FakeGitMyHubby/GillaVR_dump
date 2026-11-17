namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("GetAudioManager()", 0)]
public sealed class AudioSettings
{
	public delegate AudioConfigurationChangeHandler
	{

		public AudioConfigurationChangeHandler(object object, nint method) { }

		public virtual void Invoke(bool deviceWasChanged) { }

	}

	[CompilerGenerated]
	private static AudioConfigurationChangeHandler OnAudioConfigurationChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnAudioSystemShuttingDown; //Field offset: 0x8
	[CompilerGenerated]
	private static Action OnAudioSystemStartedUp; //Field offset: 0x10

	public static event AudioConfigurationChangeHandler OnAudioConfigurationChanged
	{
		[CompilerGenerated]
		 add { } //Length: 184
		[CompilerGenerated]
		 remove { } //Length: 184
	}

	public static double dspTime
	{
		[NativeMethod(Name = "GetDSPTime", IsThreadSafe = True)]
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

	[CompilerGenerated]
	public static void add_OnAudioConfigurationChanged(AudioConfigurationChangeHandler value) { }

	[NativeMethod(Name = "GetDSPTime", IsThreadSafe = True)]
	public static double get_dspTime() { }

	public static int get_outputSampleRate() { }

	public static AudioSpeakerMode get_speakerMode() { }

	[NativeMethod(Name = "AudioSettings::GetSampleRate", IsFreeFunction = True)]
	private static int GetSampleRate() { }

	private static AudioSpeakerMode GetSpeakerMode() { }

	[RequiredByNativeCode]
	internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged) { }

	[RequiredByNativeCode]
	internal static void InvokeOnAudioSystemShuttingDown() { }

	[RequiredByNativeCode]
	internal static void InvokeOnAudioSystemStartedUp() { }

	[CompilerGenerated]
	public static void remove_OnAudioConfigurationChanged(AudioConfigurationChangeHandler value) { }

	internal static bool StartAudioOutput() { }

	internal static bool StopAudioOutput() { }

}

