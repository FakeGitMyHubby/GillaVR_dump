namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("AudioClipBindings", 2)]
public sealed class AudioClip : AudioResource, T, IEquatable<T>
{
	public static class Mobile
	{
		[CompilerGenerated]
		private static bool <muteState>k__BackingField; //Field offset: 0x0
		private static bool _stopAudioOutputOnMute; //Field offset: 0x1
		[CompilerGenerated]
		private static Action<bool> OnMuteStateChanged; //Field offset: 0x8

		public static bool muteState
		{
			[CompilerGenerated]
			 get { } //Length: 72
			[CompilerGenerated]
			private set { } //Length: 80
		}

		public static bool stopAudioOutputOnMute
		{
			 get { } //Length: 72
		}

		[CompilerGenerated]
		public static bool get_muteState() { }

		public static bool get_stopAudioOutputOnMute() { }

		[RequiredByNativeCode]
		internal static bool InvokeIsStopAudioOutputOnMuteEnabled() { }

		[RequiredByNativeCode]
		internal static void InvokeOnMuteStateChanged(bool mute) { }

		[CompilerGenerated]
		private static void set_muteState(bool value) { }

		public static void StartAudioOutput() { }

		public static void StopAudioOutput() { }

	}

	public delegate PCMReaderCallback
	{

		public PCMReaderCallback(object object, nint method) { }

		public virtual void Invoke(float[] data) { }

	}

	[CompilerGenerated]
	private PCMReaderCallback m_PCMReaderCallback; //Field offset: 0x18
	[CompilerGenerated]
	private PCMSetPositionCallback m_PCMSetPositionCallback; //Field offset: 0x20

	private event PCMReaderCallback m_PCMReaderCallback
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private event PCMSetPositionCallback m_PCMSetPositionCallback
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[NativeProperty("ChannelCount")]
	public int channels
	{
		 get { } //Length: 120
	}

	public int frequency
	{
		 get { } //Length: 120
	}

	[NativeProperty("LengthSec")]
	public float length
	{
		 get { } //Length: 120
	}

	public AudioDataLoadState loadState
	{
		[NativeMethod(Name = "AudioClipBindings::GetLoadState", HasExplicitThis = True)]
		 get { } //Length: 120
	}

	[NativeProperty("SampleCount")]
	public int samples
	{
		 get { } //Length: 120
	}

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.isFinite
	{
		 get { } //Length: 20
	}

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.isRealtime
	{
		 get { } //Length: 20
	}

	private Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.length
	{
		 get { } //Length: 188
	}

	private AudioClip() { }

	[CompilerGenerated]
	private void add_m_PCMReaderCallback(PCMReaderCallback value) { }

	[CompilerGenerated]
	private void add_m_PCMSetPositionCallback(PCMSetPositionCallback value) { }

	private void CheckIsNotPersistent() { }

	private static AudioClip Construct_Internal() { }

	private static nint Construct_Internal_Injected() { }

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback) { }

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback) { }

	public GeneratorInstance CreateInstance(ControlContext context, Nullable<AudioFormat> nestedFormat, CreationParameters creationParameters) { }

	private void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	private static void CreateUserSound_Injected(nint _unity_self, ref ManagedSpanWrapper name, int lengthSamples, int channels, int frequency, bool stream) { }

	public int get_channels() { }

	private static int get_channels_Injected(nint _unity_self) { }

	public int get_frequency() { }

	private static int get_frequency_Injected(nint _unity_self) { }

	public float get_length() { }

	private static float get_length_Injected(nint _unity_self) { }

	[NativeMethod(Name = "AudioClipBindings::GetLoadState", HasExplicitThis = True)]
	public AudioDataLoadState get_loadState() { }

	private static AudioDataLoadState get_loadState_Injected(nint _unity_self) { }

	public int get_samples() { }

	private static int get_samples_Injected(nint _unity_self) { }

	private static bool GetData(AudioClip clip, Span<float> data, int samplesOffset) { }

	public bool GetData(float[] data, int offsetSamples) { }

	private static bool GetData_Injected(nint clip, ref ManagedSpanWrapper data, int samplesOffset) { }

	private string GetName() { }

	private static void GetName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	[RequiredByNativeCode]
	private void InvokePCMReaderCallback_Internal(float[] data) { }

	[RequiredByNativeCode]
	private void InvokePCMSetPositionCallback_Internal(int position) { }

	private bool IsLegacyFormat() { }

	private static bool IsLegacyFormat_Injected(nint _unity_self) { }

	public bool LoadAudioData() { }

	private static bool LoadAudioData_Injected(nint _unity_self) { }

	[CompilerGenerated]
	private void remove_m_PCMReaderCallback(PCMReaderCallback value) { }

	[CompilerGenerated]
	private void remove_m_PCMSetPositionCallback(PCMSetPositionCallback value) { }

	private static bool SetData(AudioClip clip, ReadOnlySpan<float> data, int samplesOffset) { }

	public bool SetData(float[] data, int offsetSamples) { }

	private static bool SetData_Injected(nint clip, ref ManagedSpanWrapper data, int samplesOffset) { }

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isFinite() { }

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isRealtime() { }

	private Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.get_length() { }

}

