//Type is in global namespace

public class GillaVoiceClient : FusionVoiceClient
{
	private sealed class <>c__DisplayClass15_0
	{
		public Recording kept; //Field offset: 0x10
		public int rate; //Field offset: 0x18
		public int channels; //Field offset: 0x1C

		public <>c__DisplayClass15_0() { }

		internal void <Recall>b__0(FrameOut<float> f) { }

	}

	private sealed class <>c__DisplayClass21_0
	{
		public string got; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal void <Fetching>b__0(bool ok, string fresh) { }

	}

	private sealed class <Send>d__33 : Func<PlayerRef, int>, T, Func<PlayerRef, int>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaVoiceChecks <>4__this; //Field offset: 0x20
		public string kind; //Field offset: 0x28
		public byte[] wav; //Field offset: 0x30
		private <>c__DisplayClass33_0 <>8__1; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Send>d__33(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private static GillaVoiceClient <Current>k__BackingField; //Field offset: 0x0
	private static int <StuckRestarts>k__BackingField; //Field offset: 0x8
	private string ticket; //Field offset: 0x100
	private bool fetching; //Field offset: 0x108
	private float retryWait; //Field offset: 0x10C
	private float nextRetry; //Field offset: 0x110
	private float nextPrune; //Field offset: 0x114
	private NetworkRunner game; //Field offset: 0x118
	private bool warned; //Field offset: 0x120
	private float notJoinedSince; //Field offset: 0x124

	public static GillaVoiceClient Current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	private bool Kept
	{
		 get { } //Length: 316
	}

	public static int StuckRestarts
	{
		 get { } //Length: 72
		private set { } //Length: 76
	}

	public GillaVoiceClient() { }

	protected override void Awake() { }

	protected override bool ConnectVoice() { }

	private void Fetch() { }

	private void Fetched(string got) { }

	private static IEnumerator Fetching(GillaVoiceClient client) { }

	public static GillaVoiceClient get_Current() { }

	private bool get_Kept() { }

	public static int get_StuckRestarts() { }

	protected override Speaker InstantiateSpeakerForRemoteVoice(int playerId, byte voiceId, object userData) { }

	protected override bool JoinVoiceRoom(string voiceRoomName) { }

	private void Later() { }

	protected override void OnDestroy() { }

	private void Recall(RemoteVoiceLink link) { }

	private static void set_Current(GillaVoiceClient value) { }

	private static void set_StuckRestarts(int value) { }

	public static bool Theirs(Speaker speaker, string user) { }

	protected override void Update() { }

	private bool VoiceFrom(int voicePlayer, string user) { }

	private string VoiceUser(int voicePlayer) { }

	private void Watch() { }

}

