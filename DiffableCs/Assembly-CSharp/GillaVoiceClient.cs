//Type is in global namespace

public class GillaVoiceClient : FusionVoiceClient
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Part> <>9__36_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <FindBody>b__36_0(Part p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public string got; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal void <Fetching>b__0(bool ok, string fresh) { }

	}

	private const float RetryFirst = null; //Field offset: 0x0
	private const float RetryMost = null; //Field offset: 0x0
	[CompilerGenerated]
	private static GillaVoiceClient <Current>k__BackingField; //Field offset: 0x0
	private string ticket; //Field offset: 0x100
	private bool fetching; //Field offset: 0x108
	private float retryWait; //Field offset: 0x10C
	private float nextRetry; //Field offset: 0x110
	private NetworkRunner game; //Field offset: 0x118
	private bool warned; //Field offset: 0x120

	public static GillaVoiceClient Current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public GillaVoiceClient() { }

	protected override void Awake() { }

	protected override bool ConnectVoice() { }

	private void Fetch() { }

	[IteratorStateMachine(typeof(<Fetching>d__16))]
	private IEnumerator Fetching() { }

	[CompilerGenerated]
	public static GillaVoiceClient get_Current() { }

	protected override Speaker InstantiateSpeakerForRemoteVoice(int playerId, byte voiceId, object userData) { }

	protected override bool JoinVoiceRoom(string voiceRoomName) { }

	private void Later() { }

	protected override void OnDestroy() { }

	[CompilerGenerated]
	private static void set_Current(GillaVoiceClient value) { }

	public static bool Theirs(Speaker speaker, string user) { }

	protected override void Update() { }

	private bool VoiceFrom(int voicePlayer, string user) { }

}

