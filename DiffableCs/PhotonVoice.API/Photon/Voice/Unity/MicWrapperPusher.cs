namespace Photon.Voice.Unity;

public class MicWrapperPusher : T, IEnumerator<JToken>, T
{
	private class DataCallback : AndroidJavaProxy
	{
		private Action<short[]> callback; //Field offset: 0x20
		private nint javaBuf; //Field offset: 0x28
		private int cntFrame; //Field offset: 0x30
		private int cntShort; //Field offset: 0x34

		public DataCallback() { }

		public void OnData() { }

		public void OnStop() { }

		public void SetCallback(Action<short[]> callback, nint javaBuf) { }

	}

	private AudioSource audioSource; //Field offset: 0x10
	private AudioClip mic; //Field offset: 0x18
	private string device; //Field offset: 0x20
	private ILogger logger; //Field offset: 0x28
	private MicWrapperPusherOnAudioFilterRead onRead; //Field offset: 0x30
	private int sampleRate; //Field offset: 0x38
	private int channels; //Field offset: 0x3C
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x40

	public int Channels
	{
		 get { } //Length: 24
	}

	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 24
	}

	public MicWrapperPusher(GameObject parent, string device, int suggestedFrequency, ILogger logger) { }

	public void Dispose() { }

	public int get_Channels() { }

	[CompilerGenerated]
	public string get_Error() { }

	public int get_SamplingRate() { }

	[CompilerGenerated]
	private void set_Error(string value) { }

	public void SetCallback(Action<float[]> callback, ObjectFactory<float[], int> bufferFactory, int optimalFrameSize) { }

}

