//Type is in global namespace

public class NetworkBootstrap : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Part> <>9__142_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Start>b__142_0(Part p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass148_0
	{
		public TaskCompletionSource<string> ticket; //Field offset: 0x10

		public <>c__DisplayClass148_0() { }

		internal void <FetchTicket>b__0(bool ok, string fresh) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass185_0
	{
		public string prefix; //Field offset: 0x10

		public <>c__DisplayClass185_0() { }

		internal string <JoinCore>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <CloseWhenMaster>d__140 : TValue, T, TSecond
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkBootstrap <>4__this; //Field offset: 0x20
		public string room; //Field offset: 0x28
		private float <until>5__2; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <CloseWhenMaster>d__140(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <Disconnect>d__182 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkBootstrap <>4__this; //Field offset: 0x28
		private int <mine>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <FetchTicket>d__148 : T1, T, T1
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskCompletionSource<string> ticket; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <FetchTicket>d__148(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <Join>d__184 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public string code; //Field offset: 0x28
		public NetworkBootstrap <>4__this; //Field offset: 0x30
		public Lobby kind; //Field offset: 0x38
		public bool probe; //Field offset: 0x3C
		private int <turnBefore>5__2; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <JoinAfterAuth>d__144 : T1, T, TUserArgsType
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkBootstrap <>4__this; //Field offset: 0x20
		private float <nextLogin>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <JoinAfterAuth>d__144(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <JoinCore>d__185 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NetworkBootstrap <>4__this; //Field offset: 0x20
		public string code; //Field offset: 0x28
		public Lobby kind; //Field offset: 0x30
		public bool probe; //Field offset: 0x34
		private <>c__DisplayClass185_0 <>8__1; //Field offset: 0x38
		private bool <ownRoom>5__2; //Field offset: 0x40
		private int <mine>5__3; //Field offset: 0x44
		private string <cameFrom>5__4; //Field offset: 0x48
		private bool <goingPublic>5__5; //Field offset: 0x50
		private string <kindCode>5__6; //Field offset: 0x58
		private Dictionary<string, SessionProperty> <properties>5__7; //Field offset: 0x60
		private bool <voiced>5__8; //Field offset: 0x68
		private StartGameResult <result>5__9; //Field offset: 0x70
		private string <failure>5__10; //Field offset: 0x78
		private NetworkRunner <mineRunner>5__11; //Field offset: 0x80
		private int <startWait>5__12; //Field offset: 0x88
		private TaskAwaiter <>u__1; //Field offset: 0x90
		private TaskCompletionSource<string> <ticket>5__13; //Field offset: 0x98
		private TaskAwaiter<Task> <>u__2; //Field offset: 0xA0
		private Task<StartGameResult> <starting>5__14; //Field offset: 0xA8

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <JoinOnceCleared>d__143 : TGetter, T, TKey
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkBootstrap <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <JoinOnceCleared>d__143(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <VerifyProof>d__547 : T, TValue, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string player; //Field offset: 0x20
		public string session; //Field offset: 0x28
		public string sig; //Field offset: 0x30
		public NetworkApe <>4__this; //Field offset: 0x38
		public string account; //Field offset: 0x40
		private <>c__DisplayClass547_0 <>8__1; //Field offset: 0x48
		public string nick; //Field offset: 0x50
		public string room; //Field offset: 0x58

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <VerifyProof>d__547(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum Lobby : int
	{
		Regular = null,
		Monster = null,
		Splash = null,
	}

	private const float CloseWaits = null; //Field offset: 0x0
	public const float SettleSeconds = null; //Field offset: 0x0
	private const string PlayerIdKey = null; //Field offset: 0x0
	private const float JoiningMost = null; //Field offset: 0x0
	private const float IdleRetry = null; //Field offset: 0x0
	private const string KindProperty = null; //Field offset: 0x0
	private const int TicketWait = null; //Field offset: 0x0
	private const int ShutdownWait = null; //Field offset: 0x0
	private const float RejoinMost = null; //Field offset: 0x0
	private const float RejoinFirst = null; //Field offset: 0x0
	private const int StartWait = null; //Field offset: 0x0
	private const float ReloginFirst = null; //Field offset: 0x0
	private const int MostFullTries = null; //Field offset: 0x0
	public const int NetVersion = null; //Field offset: 0x0
	public const int PublicCodeLength = null; //Field offset: 0x0
	private const float ReloginEvery = null; //Field offset: 0x0
	private const float StrangeRoomFor = null; //Field offset: 0x0
	private const string HomeProperty = null; //Field offset: 0x0
	public const string CodeChars = null; //Field offset: 0x0
	public static int TestRoomSize; //Field offset: 0x0
	public const string PlayTestRooms = null; //Field offset: 0x0
	public static int FullRoomsMet; //Field offset: 0x4
	[CompilerGenerated]
	private static NetworkBootstrap <Instance>k__BackingField; //Field offset: 0x8
	private static string signInSaid; //Field offset: 0x10
	private static string signInWhy; //Field offset: 0x18
	private static string loginWhy; //Field offset: 0x20
	[CompilerGenerated]
	private static string <LoginDetail>k__BackingField; //Field offset: 0x28
	public static FusionAppSettings TestAppSettings; //Field offset: 0x30
	private static string playerId; //Field offset: 0x38
	private static readonly Random pick; //Field offset: 0x40
	public static int TestStartWait; //Field offset: 0x48
	public static bool TestJoinThrows; //Field offset: 0x4C
	public NetworkObject apePrefab; //Field offset: 0x20
	[Tooltip("What every room's name starts with: this, the version, the kind of lobby and the code.")]
	public string roomName; //Field offset: 0x28
	[Header("Local rig (what the others see you do)")]
	public Transform head; //Field offset: 0x30
	[Tooltip("The collision-corrected hand followers, so your hands stop on walls for the others too.")]
	public Transform leftHand; //Field offset: 0x38
	[Tooltip("The collision-corrected hand followers, so your hands stop on walls for the others too.")]
	public Transform rightHand; //Field offset: 0x40
	public ApeColor localColor; //Field offset: 0x48
	public MicLevel mic; //Field offset: 0x50
	[Tooltip("Your ape's finger posers, left then right: what your fingers are doing.")]
	public HandPoser fingersL; //Field offset: 0x58
	[Tooltip("Your ape's finger posers, left then right: what your fingers are doing.")]
	public HandPoser fingersR; //Field offset: 0x60
	[Tooltip("Tears your own apes: which parts you have lost.")]
	public DismemberGroup tearing; //Field offset: 0x68
	[Tooltip("Sends your microphone to the room's voice chat. It owns the mic while you are in a room (the Quest lets one thing record at a time), so the mouth's MicLevel follows its loudness then.")]
	public Recorder voice; //Field offset: 0x70
	[CompilerGenerated]
	private string <RoomLabel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private string <JoinDetail>k__BackingField; //Field offset: 0x80
	private string joinWhy; //Field offset: 0x88
	[CompilerGenerated]
	private Lobby <Kind>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private string <WaitingCode>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Lobby <WaitingKind>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <Joining>k__BackingField; //Field offset: 0xA4
	private float joinedAt; //Field offset: 0xA8
	private NetworkRunner runner; //Field offset: 0xB0
	private string joining; //Field offset: 0xB8
	private string queued; //Field offset: 0xC0
	private Lobby queuedKind; //Field offset: 0xC8
	private bool waitingOnAuth; //Field offset: 0xCC
	private string pendingCode; //Field offset: 0xD0
	private string carrying; //Field offset: 0xD8
	private Lobby carryingHome; //Field offset: 0xE0
	private string probeBack; //Field offset: 0xE8
	private int fullTries; //Field offset: 0xF0
	private bool freshPublic; //Field offset: 0xF4
	private bool micAllowed; //Field offset: 0xF5
	private float micLookAt; //Field offset: 0xF8
	[CompilerGenerated]
	private bool <RoomClosedForTest>k__BackingField; //Field offset: 0xFC
	private bool wasIn; //Field offset: 0xFD
	private bool rejoining; //Field offset: 0xFE
	private Lobby rejoinKind; //Field offset: 0x100
	private string rejoinCode; //Field offset: 0x108
	private float rejoinAt; //Field offset: 0x110
	private float rejoinWait; //Field offset: 0x114
	private bool quitting; //Field offset: 0x118
	private float idleSince; //Field offset: 0x11C
	private float joiningSince; //Field offset: 0x120
	private bool authWas; //Field offset: 0x124
	private int joinTurn; //Field offset: 0x128

	public Lobby Going
	{
		 get { } //Length: 28
	}

	private static bool InPlayTest
	{
		 get { } //Length: 8
	}

	public static NetworkBootstrap Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public bool IsPublicRoom
	{
		 get { } //Length: 164
	}

	public string JoinDetail
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Joining
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Lobby Kind
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string KindLabel
	{
		 get { } //Length: 88
	}

	public static string LoginDetail
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public string OfflineWhy
	{
		 get { } //Length: 800
	}

	public int PlayerCount
	{
		 get { } //Length: 156
	}

	public static string PlayerId
	{
		 get { } //Length: 488
	}

	private string Prefix
	{
		 get { } //Length: 364
	}

	public bool Rejoining
	{
		 get { } //Length: 172
	}

	public bool RejoinsByCode
	{
		 get { } //Length: 32
	}

	public bool RoomClosedForTest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string RoomCode
	{
		 get { } //Length: 260
	}

	public string RoomLabel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string RoomName
	{
		 get { } //Length: 176
	}

	public static string RoomTag
	{
		 get { } //Length: 112
	}

	public NetworkRunner Runner
	{
		 get { } //Length: 8
	}

	public bool Settled
	{
		 get { } //Length: 172
	}

	public static bool ShiftAuthNeeded
	{
		 get { } //Length: 144
	}

	public string WaitingCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Lobby WaitingKind
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static NetworkBootstrap() { }

	public NetworkBootstrap() { }

	private void Awake() { }

	public static string BanSaid() { }

	private static string Carried(Lobby kind) { }

	private static Nullable<Lobby> CarriedKind(string code) { }

	public string CarriedTo(Lobby kind) { }

	public void CloseRoom(string room) { }

	[IteratorStateMachine(typeof(<CloseWhenMaster>d__140))]
	private IEnumerator CloseWhenMaster(string room) { }

	[AsyncStateMachine(typeof(<Disconnect>d__182))]
	public void Disconnect() { }

	[IteratorStateMachine(typeof(<FetchTicket>d__148))]
	private IEnumerator FetchTicket(TaskCompletionSource<string> ticket) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetWhy() { }

	public Lobby get_Going() { }

	private static bool get_InPlayTest() { }

	[CompilerGenerated]
	public static NetworkBootstrap get_Instance() { }

	public bool get_IsPublicRoom() { }

	[CompilerGenerated]
	public string get_JoinDetail() { }

	[CompilerGenerated]
	public bool get_Joining() { }

	[CompilerGenerated]
	public Lobby get_Kind() { }

	public string get_KindLabel() { }

	[CompilerGenerated]
	public static string get_LoginDetail() { }

	public string get_OfflineWhy() { }

	public int get_PlayerCount() { }

	public static string get_PlayerId() { }

	private string get_Prefix() { }

	public bool get_Rejoining() { }

	public bool get_RejoinsByCode() { }

	[CompilerGenerated]
	public bool get_RoomClosedForTest() { }

	public string get_RoomCode() { }

	[CompilerGenerated]
	public string get_RoomLabel() { }

	public string get_RoomName() { }

	public static string get_RoomTag() { }

	public NetworkRunner get_Runner() { }

	public bool get_Settled() { }

	public static bool get_ShiftAuthNeeded() { }

	[CompilerGenerated]
	public string get_WaitingCode() { }

	[CompilerGenerated]
	public Lobby get_WaitingKind() { }

	private static bool Has(string text, string word) { }

	private Lobby HomeOf(Lobby otherwise) { }

	public static bool IsGamesPublicRoom(string session) { }

	[AsyncStateMachine(typeof(<Join>d__184))]
	private void Join(Lobby kind, string code, bool probe = null) { }

	[IteratorStateMachine(typeof(<JoinAfterAuth>d__144))]
	private IEnumerator JoinAfterAuth() { }

	[AsyncStateMachine(typeof(<JoinCore>d__185))]
	private Task JoinCore(Lobby kind, string code, bool probe) { }

	public void JoinLobby(Lobby kind, string code) { }

	[IteratorStateMachine(typeof(<JoinOnceCleared>d__143))]
	private IEnumerator JoinOnceCleared() { }

	public void JoinRoom(string code) { }

	public static string JoinWhy(ShutdownReason reason, string message) { }

	public void Kick() { }

	public void KickFromRoom() { }

	private static string KickSaid() { }

	public static string KindCode(Lobby kind) { }

	public static Lobby KindOf(string code) { }

	public static string LabelOf(Lobby kind) { }

	[AsyncStateMachine(typeof(<Leave>d__180))]
	private static Task Leave(NetworkRunner r, string what) { }

	private static string LoginReachWhy(long code, string error) { }

	public static string LoginWhy(FailKind kind, string error, long httpCode = null, string httpError = null) { }

	public static string NewPublicCode() { }

	public static void NoteLogin(Outcome outcome) { }

	private void OnApplicationQuit() { }

	private void OnAuthLost() { }

	private void OnDestroy() { }

	private static string ReachWhy(string p) { }

	public void RejoinPublicInstead() { }

	private static void Relogin() { }

	private void RetryLater(Lobby kind, string code) { }

	private Lobby RoomKind(Lobby otherwise) { }

	[CompilerGenerated]
	private static void set_Instance(NetworkBootstrap value) { }

	[CompilerGenerated]
	private void set_JoinDetail(string value) { }

	[CompilerGenerated]
	private void set_Joining(bool value) { }

	[CompilerGenerated]
	private void set_Kind(Lobby value) { }

	[CompilerGenerated]
	private static void set_LoginDetail(string value) { }

	[CompilerGenerated]
	private void set_RoomClosedForTest(bool value) { }

	[CompilerGenerated]
	private void set_RoomLabel(string value) { }

	[CompilerGenerated]
	private void set_WaitingCode(string value) { }

	[CompilerGenerated]
	private void set_WaitingKind(Lobby value) { }

	public static void SetPlayerId(string id) { }

	public static string Shown(string code) { }

	private static string SigningInWhy() { }

	public static string SignInWhy(string problem) { }

	private void Start() { }

	public string TakeWaiting(Lobby kind) { }

	public static AuthenticationValues TicketAuth(string ticket) { }

	private void Update() { }

	private void VoiceToMic() { }

	private void WatchForDrop() { }

	private static string Words(string said, int most) { }

}

