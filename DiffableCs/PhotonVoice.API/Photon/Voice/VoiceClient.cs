namespace Photon.Voice;

public class VoiceClient : T
{
	private sealed class <>c__DisplayClass85_0
	{
		public VoiceClient <>4__this; //Field offset: 0x10
		public VoiceInfo voiceInfo; //Field offset: 0x18
		public int channelId; //Field offset: 0x48
		public VoiceCreateOptions options; //Field offset: 0x50

		public <>c__DisplayClass85_0() { }

		internal LocalVoice <CreateLocalVoice>b__0(byte vId, int chId) { }

	}

	private sealed class <>c__DisplayClass86_0`1
	{
		public VoiceClient <>4__this; //Field offset: 0x0
		public VoiceInfo voiceInfo; //Field offset: 0x0
		public IAudioDesc audioSourceDesc; //Field offset: 0x0
		public int channelId; //Field offset: 0x0
		public VoiceCreateOptions options; //Field offset: 0x0

		public <>c__DisplayClass86_0`1() { }

		internal LocalVoice <CreateLocalVoiceAudio>b__0(byte vId, int chId) { }

	}

	private sealed class <>c__DisplayClass87_0
	{
		public LocalVoiceAudio<short> localVoice; //Field offset: 0x10
		public ArrayPoolSet<float> sourceBufFactory; //Field offset: 0x18

		public <>c__DisplayClass87_0() { }

		internal void <CreateLocalVoiceAudioFromSource>b__0(float[] buf) { }

	}

	private sealed class <>c__DisplayClass87_1
	{
		public LocalVoiceAudio<float> localVoice; //Field offset: 0x10

		public <>c__DisplayClass87_1() { }

		internal void <CreateLocalVoiceAudioFromSource>b__1(float[] buf) { }

	}

	private sealed class <>c__DisplayClass87_2
	{
		public LocalVoiceAudio<float> localVoice; //Field offset: 0x10
		public ArrayPoolSet<short> sourceBufFactory; //Field offset: 0x18

		public <>c__DisplayClass87_2() { }

		internal void <CreateLocalVoiceAudioFromSource>b__2(short[] buf) { }

	}

	private sealed class <>c__DisplayClass87_3
	{
		public LocalVoiceAudio<short> localVoice; //Field offset: 0x10

		public <>c__DisplayClass87_3() { }

		internal void <CreateLocalVoiceAudioFromSource>b__3(short[] buf) { }

	}

	public struct CreateOptions
	{
		public static CreateOptions Default; //Field offset: 0x0
		public byte VoiceIDMin; //Field offset: 0x0
		public byte VoiceIDMax; //Field offset: 0x1

		private static CreateOptions() { }

	}

	private class FragmentedPoolSlot : PlayFabRequestEvent<AddUserVirtualCurrencyRequest>
	{
		private bool <IsFree>k__BackingField; //Field offset: 0x10
		private byte[] buf; //Field offset: 0x18

		public byte[] Buf
		{
			 get { } //Length: 8
			 set { } //Length: 32
		}

		public bool IsFree
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public FragmentedPoolSlot() { }

		public void Dispose() { }

		public byte[] get_Buf() { }

		public bool get_IsFree() { }

		public void set_Buf(byte[] value) { }

		private void set_IsFree(bool value) { }

	}

	public delegate RemoteVoiceInfoDelegate
	{

		public RemoteVoiceInfoDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(int channelId, int playerId, byte voiceId, VoiceInfo voiceInfo, ref RemoteVoiceOptions options, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref RemoteVoiceOptions options, IAsyncResult result) { }

		public virtual void Invoke(int channelId, int playerId, byte voiceId, VoiceInfo voiceInfo, ref RemoteVoiceOptions options) { }

	}

	internal IVoiceTransport transport; //Field offset: 0x10
	internal ILogger logger; //Field offset: 0x18
	private bool <ThreadingEnabled>k__BackingField; //Field offset: 0x20
	private int <EventsLost>k__BackingField; //Field offset: 0x24
	private int <FramesLost>k__BackingField; //Field offset: 0x28
	private int <FramesFragPart>k__BackingField; //Field offset: 0x2C
	private int <FramesRecovered>k__BackingField; //Field offset: 0x30
	private int <FramesLate>k__BackingField; //Field offset: 0x34
	private int <FramesReceived>k__BackingField; //Field offset: 0x38
	private int <FramesReceivedFEC>k__BackingField; //Field offset: 0x3C
	private int <FramesTryFEC>k__BackingField; //Field offset: 0x40
	private int <FramesReceivedFragments>k__BackingField; //Field offset: 0x44
	private int <FramesReceivedFragmented>k__BackingField; //Field offset: 0x48
	private int <RoundTripTime>k__BackingField; //Field offset: 0x4C
	private int <RoundTripTimeVariance>k__BackingField; //Field offset: 0x50
	private bool <SuppressInfoDuplicateWarning>k__BackingField; //Field offset: 0x54
	private RemoteVoiceInfoDelegate <OnRemoteVoiceInfoAction>k__BackingField; //Field offset: 0x58
	private int <DebugLostPercent>k__BackingField; //Field offset: 0x60
	private Dictionary<Codec, int> remoteVoiceDelayFramesPerCodec; //Field offset: 0x68
	private byte voiceIDMin; //Field offset: 0x70
	private byte voiceIDMax; //Field offset: 0x71
	private byte voiceIdLast; //Field offset: 0x72
	private Dictionary<byte, LocalVoice> localVoices; //Field offset: 0x78
	private Dictionary<int, List<LocalVoice>> localVoicesPerChannel; //Field offset: 0x80
	private Dictionary<int, Dictionary<byte, RemoteVoice>> remoteVoices; //Field offset: 0x88
	private Random rnd; //Field offset: 0x90

	public int DebugLostPercent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int EventsLost
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesFragPart
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesLate
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesLost
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesReceived
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int FramesReceivedFEC
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesReceivedFragmented
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesReceivedFragments
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesRecovered
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int FramesSent
	{
		 get { } //Length: 384
	}

	public int FramesSentBytes
	{
		 get { } //Length: 384
	}

	public int FramesTryFEC
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public IEnumerable<LocalVoice> LocalVoices
	{
		 get { } //Length: 208
	}

	public RemoteVoiceInfoDelegate OnRemoteVoiceInfoAction
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IEnumerable<RemoteVoiceInfo> RemoteVoiceInfos
	{
		 get { } //Length: 128
	}

	public int RoundTripTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int RoundTripTimeVariance
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool SuppressInfoDuplicateWarning
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ThreadingEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VoiceClient(IVoiceTransport transport, ILogger logger, CreateOptions opt = null) { }

	private void addVoice(byte newId, int channelId, LocalVoice v) { }

	internal string channelStr(int channelId) { }

	private void clearRemoteVoices() { }

	private void clearRemoteVoicesInChannel(int channelId) { }

	private void clearRemoteVoicesInChannelForPlayer(int channelId, int playerId) { }

	private LocalVoice createLocalVoice(int channelId, Func<byte, int, LocalVoice> voiceFactory) { }

	public LocalVoice CreateLocalVoice(VoiceInfo voiceInfo, int channelId, VoiceCreateOptions options = null) { }

	public LocalVoiceAudio<T> CreateLocalVoiceAudio(VoiceInfo voiceInfo, IAudioDesc audioSourceDesc, int channelId, VoiceCreateOptions options = null) { }

	public LocalVoice CreateLocalVoiceAudioFromSource(VoiceInfo voiceInfo, IAudioDesc source, AudioSampleType sampleType, int channelId, VoiceCreateOptions options = null) { }

	public void Dispose() { }

	public int get_DebugLostPercent() { }

	public int get_EventsLost() { }

	public int get_FramesFragPart() { }

	public int get_FramesLate() { }

	public int get_FramesLost() { }

	public int get_FramesReceived() { }

	public int get_FramesReceivedFEC() { }

	public int get_FramesReceivedFragmented() { }

	public int get_FramesReceivedFragments() { }

	public int get_FramesRecovered() { }

	public int get_FramesSent() { }

	public int get_FramesSentBytes() { }

	public int get_FramesTryFEC() { }

	public IEnumerable<LocalVoice> get_LocalVoices() { }

	public RemoteVoiceInfoDelegate get_OnRemoteVoiceInfoAction() { }

	public IEnumerable<RemoteVoiceInfo> get_RemoteVoiceInfos() { }

	public int get_RoundTripTime() { }

	public int get_RoundTripTimeVariance() { }

	public bool get_SuppressInfoDuplicateWarning() { }

	public bool get_ThreadingEnabled() { }

	private byte getNewVoiceId() { }

	private byte idInc(byte id) { }

	public IEnumerable<LocalVoice> LocalVoicesInChannel(int channelId) { }

	public void LogSpacingProfiles() { }

	public void LogStats() { }

	public void onFrame(int playerId, byte voiceId, ushort evNumber, ref FrameBuffer receivedBytes, bool isLocalPlayer) { }

	public void onJoinAllChannels() { }

	public void onJoinChannel(int channelId) { }

	public void onLeaveAllChannels() { }

	public void onLeaveChannel(int channel) { }

	public void onPlayerJoin(int channelId, int playerId) { }

	public void onPlayerJoin(int playerId) { }

	public void onPlayerLeave(int channelId, int playerId) { }

	public void onPlayerLeave(int playerId) { }

	public void onVoiceInfo(int channelId, int playerId, byte voiceId, int eventBufferSize, VoiceInfo info) { }

	public void onVoiceRemove(int playerId, byte[] voiceIds) { }

	internal string playerStr(int playerId) { }

	public void RemoveLocalVoice(LocalVoice voice) { }

	public void Service() { }

	public void set_DebugLostPercent(int value) { }

	internal void set_EventsLost(int value) { }

	internal void set_FramesFragPart(int value) { }

	internal void set_FramesLate(int value) { }

	internal void set_FramesLost(int value) { }

	private void set_FramesReceived(int value) { }

	internal void set_FramesReceivedFEC(int value) { }

	internal void set_FramesReceivedFragmented(int value) { }

	internal void set_FramesReceivedFragments(int value) { }

	internal void set_FramesRecovered(int value) { }

	internal void set_FramesTryFEC(int value) { }

	public void set_OnRemoteVoiceInfoAction(RemoteVoiceInfoDelegate value) { }

	private void set_RoundTripTime(int value) { }

	private void set_RoundTripTimeVariance(int value) { }

	public void set_SuppressInfoDuplicateWarning(bool value) { }

	public void set_ThreadingEnabled(bool value) { }

	public void SetRemoteVoiceDelayFrames(Func<Codec, bool> predicate, int delayFrames) { }

	public void SetRemoteVoiceDelayFrames(Codec codec, int delayFrames) { }

}

