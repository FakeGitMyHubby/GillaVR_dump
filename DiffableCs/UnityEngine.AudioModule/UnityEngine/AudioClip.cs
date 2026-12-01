namespace UnityEngine;

public sealed class AudioClip : AudioResource, PlayFabRequestEvent<ListDataConnectionsRequest>, T
{
	public static class Mobile
	{
		private static bool <muteState>k__BackingField; //Field offset: 0x0
		private static bool _stopAudioOutputOnMute; //Field offset: 0x1
		private static Action<bool> OnMuteStateChanged; //Field offset: 0x8

		public static bool muteState
		{
			 get { } //Length: 72
			private set { } //Length: 80
		}

		public static bool stopAudioOutputOnMute
		{
			 get { } //Length: 72
		}

		public static bool get_muteState() { }

		public static bool get_stopAudioOutputOnMute() { }

		internal static bool InvokeIsStopAudioOutputOnMuteEnabled() { }

		internal static void InvokeOnMuteStateChanged(bool mute) { }

		private static void set_muteState(bool value) { }

		public static void StartAudioOutput() { }

		public static void StopAudioOutput() { }

	}

	public delegate PCMReaderCallback
	{

		public PCMReaderCallback(object object, nint method) { }

		public virtual void Invoke(float[] data) { }

	}

	private PCMReaderCallback m_PCMReaderCallback; //Field offset: 0x18
	private PCMSetPositionCallback m_PCMSetPositionCallback; //Field offset: 0x20

	private event PCMReaderCallback m_PCMReaderCallback
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	private event PCMSetPositionCallback m_PCMSetPositionCallback
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public int channels
	{
		 get { } //Length: 120
	}

	public int frequency
	{
		 get { } //Length: 120
	}

	public float length
	{
		 get { } //Length: 120
	}

	public AudioDataLoadState loadState
	{
		 get { } //Length: 120
	}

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

	private void add_m_PCMReaderCallback(PCMReaderCallback value) { }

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

	public AudioDataLoadState get_loadState() { }

	private static AudioDataLoadState get_loadState_Injected(nint _unity_self) { }

	public int get_samples() { }

	private static int get_samples_Injected(nint _unity_self) { }

	private static bool GetData(AudioClip clip, Span<float> data, int samplesOffset) { }

	public bool GetData(float[] data, int offsetSamples) { }

	private static bool GetData_Injected(nint clip, ref ManagedSpanWrapper data, int samplesOffset) { }

	private string GetName() { }

	private static void GetName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	private void InvokePCMReaderCallback_Internal(float[] data) { }

	private void InvokePCMSetPositionCallback_Internal(int position) { }

	private bool IsLegacyFormat() { }

	private static bool IsLegacyFormat_Injected(nint _unity_self) { }

	public bool LoadAudioData() { }

	private static bool LoadAudioData_Injected(nint _unity_self) { }

	private void remove_m_PCMReaderCallback(PCMReaderCallback value) { }

	private void remove_m_PCMSetPositionCallback(PCMSetPositionCallback value) { }

	private static bool SetData(AudioClip clip, ReadOnlySpan<float> data, int samplesOffset) { }

	public bool SetData(float[] data, int offsetSamples) { }

	private static bool SetData_Injected(nint clip, ref ManagedSpanWrapper data, int samplesOffset) { }

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isFinite() { }

	private bool UnityEngine.Audio.GeneratorInstance.ICapabilities.get_isRealtime() { }

	private Nullable<DiscreteTime> UnityEngine.Audio.GeneratorInstance.ICapabilities.get_length() { }

}

