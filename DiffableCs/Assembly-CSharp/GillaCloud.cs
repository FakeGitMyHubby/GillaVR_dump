//Type is in global namespace

public class GillaCloud : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Outcome> <>9__54_0; //Field offset: 0x8
		public static Action<string> <>9__55_1; //Field offset: 0x10
		public static Action<UpdateUserTitleDisplayNameResult> <>9__98_0; //Field offset: 0x18
		public static Action<PlayFabError> <>9__98_1; //Field offset: 0x20
		public static Action<PlayFabError> <>9__109_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <Arrive>b__98_0(UpdateUserTitleDisplayNameResult _) { }

		internal void <Arrive>b__98_1(PlayFabError error) { }

		internal void <BeginShiftAuth>b__54_0(Outcome outcome) { }

		internal void <BindPhoton>b__55_1(string why) { }

		internal void <LoadProfile>b__109_1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass107_0
	{
		public GillaCloud <>4__this; //Field offset: 0x10
		public int count; //Field offset: 0x18
		public string function; //Field offset: 0x20

		public <>c__DisplayClass107_0() { }

		internal void <SendNext>b__0(Reply reply) { }

		internal void <SendNext>b__1(string why) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass111_0
	{
		public Action<string> failed; //Field offset: 0x10
		public string function; //Field offset: 0x18
		public Action<string> done; //Field offset: 0x20

		public <>c__DisplayClass111_0() { }

		internal void <Run>b__0(ExecuteCloudScriptResult result) { }

		internal void <Run>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		public Action<bool, string> done; //Field offset: 0x10

		public <>c__DisplayClass112_0() { }

		internal void <ModAct>b__0(string json) { }

		internal void <ModAct>b__1(string why) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass115_0
	{
		public string function; //Field offset: 0x10
		public Action<Reply> done; //Field offset: 0x18
		public Action<string> failed; //Field offset: 0x20
		public GillaCloud <>4__this; //Field offset: 0x28

		public <>c__DisplayClass115_0() { }

		internal void <Call>b__0(ExecuteCloudScriptResult result) { }

		internal void <Call>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public int sending; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal void <Save>b__0(UpdateUserDataResult _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public string uid; //Field offset: 0x10

		public <>c__DisplayClass55_0() { }

		internal void <BindPhoton>b__0(string json) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass85_0
	{
		public GillaCloud <>4__this; //Field offset: 0x10
		public int route; //Field offset: 0x18
		public int tried; //Field offset: 0x1C
		public Action<Reply> <>9__1; //Field offset: 0x20
		public Action<string> <>9__2; //Field offset: 0x28

		public <>c__DisplayClass85_0() { }

		internal void <TryRoute>b__0(string nonce) { }

		internal void <TryRoute>b__1(Reply reply) { }

		internal void <TryRoute>b__2(string why) { }

	}

	[CompilerGenerated]
	private sealed class <AskSignIn>d__89 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string metaId; //Field offset: 0x20
		public string nonce; //Field offset: 0x28
		public string url; //Field offset: 0x30
		public Action<Reply> got; //Field offset: 0x38
		public Action<string> failed; //Field offset: 0x40
		private UnityWebRequest <request>5__2; //Field offset: 0x48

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
		public <AskSignIn>d__89(int <>1__state) { }

		private void <>m__Finally1() { }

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
	private sealed class <FreshTicketForShiftAuth>d__102 : T, TKey, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public bool turnedDown; //Field offset: 0x20
		private float <until>5__2; //Field offset: 0x24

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
		public <FreshTicketForShiftAuth>d__102(int <>1__state) { }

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

	private class ModReply
	{
		public string refused; //Field offset: 0x10
		public string did; //Field offset: 0x18
		public string name; //Field offset: 0x20
		public long until; //Field offset: 0x28

		public ModReply() { }

	}

	public class Reply
	{
		public string ticket; //Field offset: 0x10
		public string player; //Field offset: 0x18
		public string refused; //Field offset: 0x20
		public string banReason; //Field offset: 0x28
		public long banUntil; //Field offset: 0x30
		public bool banForever; //Field offset: 0x38
		public int coins; //Field offset: 0x3C
		public int bolts; //Field offset: 0x40
		public int xp; //Field offset: 0x44
		public int day; //Field offset: 0x48
		public int dailyGiven; //Field offset: 0x4C
		public long nextDaily; //Field offset: 0x50
		public string[] owned; //Field offset: 0x58
		public int[] claimed; //Field offset: 0x60

		public Reply() { }

	}

	private class SignInBody
	{
		public string metaId; //Field offset: 0x10
		public string nonce; //Field offset: 0x18
		public string failed; //Field offset: 0x20
		public int build; //Field offset: 0x28

		public SignInBody() { }

	}

	public const string TitleId = null; //Field offset: 0x0
	private const double TicketHours = null; //Field offset: 0x0
	private const float SignInGiveUpAfter = null; //Field offset: 0x0
	private const float SignInMostRetry = null; //Field offset: 0x0
	private const float SignInFirstRetry = null; //Field offset: 0x0
	private const float ProfileEvery = null; //Field offset: 0x0
	private const float SendRetry = null; //Field offset: 0x0
	private const float StateEvery = null; //Field offset: 0x0
	private const string ProfileKey = null; //Field offset: 0x0
	private const string QueueKey = null; //Field offset: 0x0
	private const int SignInTimeout = null; //Field offset: 0x0
	private const string SignInRouteKey = null; //Field offset: 0x0
	private static readonly string[] SignInUrls; //Field offset: 0x0
	private const float SendEvery = null; //Field offset: 0x0
	private static GillaCloud instance; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <SignedIn>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <Banned>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private static long <BanUntil>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <BanForever>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static string <BanWhy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static string <Problem>k__BackingField; //Field offset: 0x30
	private static string photonBound; //Field offset: 0x38
	private static string photonBinding; //Field offset: 0x40
	[CompilerGenerated]
	private static int <ReportsSent>k__BackingField; //Field offset: 0x48
	private static string reachKind; //Field offset: 0x50
	private static int reachFails; //Field offset: 0x58
	private static DateTime ticketAt; //Field offset: 0x60
	private string metaId; //Field offset: 0x20
	private Action<Action<string>> askProof; //Field offset: 0x28
	private readonly List<string> queue; //Field offset: 0x30
	private int sendingCount; //Field offset: 0x38
	private bool signingIn; //Field offset: 0x3C
	private bool attempting; //Field offset: 0x3D
	private bool profileUnsaved; //Field offset: 0x3E
	private bool applying; //Field offset: 0x3F
	private float nextSend; //Field offset: 0x40
	private float nextProfile; //Field offset: 0x44
	private float nextState; //Field offset: 0x48
	private bool shiftAuthAfterTerms; //Field offset: 0x4C
	private float nextTermsLook; //Field offset: 0x50
	private bool rejoin; //Field offset: 0x54
	private bool stateAsking; //Field offset: 0x55

	public static bool BanForever
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool Banned
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static long BanUntil
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static string BanWhy
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string Problem
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static int ReportsSent
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static bool SignedIn
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool TermsHoldShiftAuth
	{
		 get { } //Length: 176
	}

	private static GillaCloud() { }

	public GillaCloud() { }

	[CompilerGenerated]
	private void <AskForState>b__104_0(Reply reply) { }

	[CompilerGenerated]
	private void <AskForState>b__104_1(string why) { }

	[CompilerGenerated]
	private void <LoadProfile>b__109_0(GetUserDataResult result) { }

	[CompilerGenerated]
	private void <SaveProfile>b__110_0(UpdateUserDataResult _) { }

	[CompilerGenerated]
	private void <SaveProfile>b__110_1(PlayFabError error) { }

	[CompilerGenerated]
	private void <SendReport>b__106_0(ReportPlayerClientResult result) { }

	[CompilerGenerated]
	private void <SendReport>b__106_1(PlayFabError error) { }

	private void Adopt(Reply reply) { }

	private void Arrive(string player) { }

	private void AskForState() { }

	[IteratorStateMachine(typeof(<AskSignIn>d__89))]
	private static IEnumerator AskSignIn(string url, string metaId, string nonce, Action<Reply> got, Action<string> failed) { }

	private void Attempt() { }

	public static void Ban(long until, bool forever, string why) { }

	private void BeBanned() { }

	private void BeginShiftAuth() { }

	private void BeginSignIn() { }

	public static void BindPhoton(string uid) { }

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Boot() { }

	public static void Bought(List<string> names) { }

	public static void BoughtBundle(string name) { }

	public static void BoughtXp(int xp) { }

	private void Call(string function, Dictionary<string, object> args, Action<Reply> done, Action<string> failed) { }

	private static bool ClockBehind() { }

	public static void Earned(int bolts) { }

	private static void Enqueue(string op) { }

	private void Failed(string why) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[IteratorStateMachine(typeof(<FreshTicketForShiftAuth>d__102))]
	private static IEnumerator FreshTicketForShiftAuth(bool turnedDown) { }

	[CompilerGenerated]
	public static bool get_BanForever() { }

	[CompilerGenerated]
	public static bool get_Banned() { }

	[CompilerGenerated]
	public static long get_BanUntil() { }

	[CompilerGenerated]
	public static string get_BanWhy() { }

	[CompilerGenerated]
	public static string get_Problem() { }

	[CompilerGenerated]
	public static int get_ReportsSent() { }

	[CompilerGenerated]
	public static bool get_SignedIn() { }

	public static bool get_TermsHoldShiftAuth() { }

	private static void LeaveRoom() { }

	private void LoadProfile() { }

	private static void Make() { }

	public static void MetaUser(string id, Action<Action<string>> proof) { }

	public static void ModAct(string player, string action, int minutes, string reason, string room, Action<bool, string> done) { }

	private static string ModRefusal(string why) { }

	private void OnApplicationPause(bool paused) { }

	public static void OwnerGave(int coins, int bolts, int xp) { }

	public static void PlayedRound() { }

	public static void ProfileChanged() { }

	public static void QuestClaimed(int day, int quest) { }

	public static string ReachKind(string error) { }

	public static void RedeemPurchases(string sku) { }

	public static void Reported(string player, string comment) { }

	public static void RetryShiftAuth() { }

	public static void Run(string function, Dictionary<string, object> args, Action<string> done, Action<string> failed) { }

	private void SaveProfile() { }

	private void SaveQueue() { }

	private void SendNext() { }

	private void SendReport(string op) { }

	private void SessionLost() { }

	[CompilerGenerated]
	private static void set_BanForever(bool value) { }

	[CompilerGenerated]
	private static void set_Banned(bool value) { }

	[CompilerGenerated]
	private static void set_BanUntil(long value) { }

	[CompilerGenerated]
	private static void set_BanWhy(string value) { }

	[CompilerGenerated]
	private static void set_Problem(string value) { }

	[CompilerGenerated]
	private static void set_ReportsSent(int value) { }

	[CompilerGenerated]
	private static void set_SignedIn(bool value) { }

	[IteratorStateMachine(typeof(<SignIn>d__83))]
	private IEnumerator SignIn() { }

	public static void SpentBolts(string item) { }

	public static bool TicketStale(DateTime began, DateTime now, bool turnedDown) { }

	private void TryRoute(int route, int tried) { }

	public static void Unban() { }

	private void Update() { }

}

