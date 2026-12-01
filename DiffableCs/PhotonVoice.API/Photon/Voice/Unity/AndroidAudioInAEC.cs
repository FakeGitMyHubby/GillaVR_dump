namespace Photon.Voice.Unity;

public class AndroidAudioInAEC : T, PlayFabRequestEvent<ChangeMemberRoleRequest>, T, PlayFabRequestEvent<ConfigurePSNEventStreamsRequest>
{
	private class LBCLogger : PlayFabRequestEvent<CancelTradeRequest>
	{
		private Realtime5Transport lbt; //Field offset: 0x10

		public LogLevel Level
		{
			 get { } //Length: 60
		}

		public LBCLogger(Realtime5Transport lbt) { }

		public LogLevel get_Level() { }

		public void Log(LogLevel level, string fmt, object[] args) { }

	}

	private AndroidJavaObject audioIn; //Field offset: 0x10
	private nint javaBuf; //Field offset: 0x18
	private ILogger logger; //Field offset: 0x20
	private int audioInSampleRate; //Field offset: 0x28
	private DataCallback callback; //Field offset: 0x30
	private string <Error>k__BackingField; //Field offset: 0x38

	public int Channels
	{
		 get { } //Length: 8
	}

	public string Error
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 8
	}

	public AndroidAudioInAEC(ILogger logger, bool enableAEC = null, bool enableAGC = null, bool enableNS = null) { }

	public void Dispose() { }

	public int get_Channels() { }

	public string get_Error() { }

	public int get_SamplingRate() { }

	public void Reset() { }

	private void set_Error(string value) { }

	public void SetCallback(Action<short[]> callback, ObjectFactory<short[], int> bufferFactory, int optimalFrameSize) { }

}

