namespace Photon.Voice;

internal class RemoteVoice : IEnumerator<BsonProperty>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<short, short> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal short <get_Max>b__13_0(short v) { }

	}

	private const int MAX_EV_BUF_SIZE = null; //Field offset: 0x0
	private const int FEC_EVENT_TIMEOUT_INF = null; //Field offset: 0x0
	private static FrameBuffer nullFrame; //Field offset: 0x0
	private int EV_BUF_SIZE; //Field offset: 0x10
	[CompilerGenerated]
	private VoiceInfo <Info>k__BackingField; //Field offset: 0x18
	internal RemoteVoiceOptions options; //Field offset: 0x48
	internal int channelId; //Field offset: 0x98
	[CompilerGenerated]
	private int <DelayFrames>k__BackingField; //Field offset: 0x9C
	protected bool threadingEnabled; //Field offset: 0xA0
	private bool disposed; //Field offset: 0xA1
	private object disposeLock; //Field offset: 0xA8
	private int receiving; //Field offset: 0xB0
	private bool decoding; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly string <shortName>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly string <LogPrefix>k__BackingField; //Field offset: 0xC0
	private SpacingProfile receiveSpacingProfile; //Field offset: 0xC8
	private VoiceClient voiceClient; //Field offset: 0xD0
	private FrameBuffer[] eventQueue; //Field offset: 0xD8
	private int[] eventQueueLock; //Field offset: 0xE0
	private byte frameWritePos; //Field offset: 0xE8
	private byte frameReadPos; //Field offset: 0xE9
	private ushort eventReadPos; //Field offset: 0xEA
	private AutoResetEvent frameQueueReady; //Field offset: 0xF0
	private int flushingFrameNum; //Field offset: 0xF8
	private ConcurrentQueue<FrameBuffer> configFrameQueue; //Field offset: 0x100
	private bool started; //Field offset: 0x108
	private FragmentedPoolSlot[] fragmentedPool; //Field offset: 0x110
	private FrameBuffer[] fecQueue; //Field offset: 0x118
	private int[] fecQueueLock; //Field offset: 0x120
	private ushort[] fecXoredEvents; //Field offset: 0x128
	private byte fecEventTimeout; //Field offset: 0x130
	private int QUEUE_CLEAR_LAG; //Field offset: 0x134
	private bool fragmentDetected; //Field offset: 0x138
	private int partAssmblPos; //Field offset: 0x13C
	private byte[] partAssmblBuffer; //Field offset: 0x140
	private IDisposable partAssmblDisposer; //Field offset: 0x148
	private FragmentedPoolSlot[] partPool; //Field offset: 0x150

	internal int DelayFrames
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal VoiceInfo Info
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		private set { } //Length: 40
	}

	public string LogPrefix
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ReceiveSpacingProfileDump
	{
		 get { } //Length: 20
	}

	public int ReceiveSpacingProfileMax
	{
		 get { } //Length: 20
	}

	private string shortName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static RemoteVoice() { }

	internal RemoteVoice(VoiceClient client, RemoteVoiceOptions options, int channelId, int playerId, byte voiceId, VoiceInfo info, int eventBufferSize) { }

	private void decodeQueue() { }

	private void decoderInput(ref FrameBuffer buf) { }

	private void decoderInputPartial(ref FrameBuffer buf) { }

	private void decodeThread() { }

	public void Dispose() { }

	private byte[] fragmentedPoolGetSlot(FragmentedPoolSlot[] pool, int size, out IDisposable disposer) { }

	[CompilerGenerated]
	internal int get_DelayFrames() { }

	[CompilerGenerated]
	internal VoiceInfo get_Info() { }

	[CompilerGenerated]
	public string get_LogPrefix() { }

	public string get_ReceiveSpacingProfileDump() { }

	public int get_ReceiveSpacingProfileMax() { }

	[CompilerGenerated]
	private string get_shortName() { }

	private ushort processFrame(ushort begEvNum, byte maxFrameReadPos) { }

	private void processLostEvent(ushort lostEvNum, ref FrameBuffer lostEv) { }

	internal void receiveBytes(ref FrameBuffer receivedBytes, ushort evNumber) { }

	public void ReceiveSpacingProfileStart() { }

	private bool recoverLostEvent(ushort lostEvNum, ref FrameBuffer lostEv, ushort fecEvNum, ref FrameBuffer fecEv) { }

	internal void removeAndDispose() { }

	[CompilerGenerated]
	internal void set_DelayFrames(int value) { }

	[CompilerGenerated]
	private void set_Info(VoiceInfo value) { }

}

