//Type is in global namespace

public class GillaParty : MonoBehaviour
{
	private sealed class <>c__DisplayClass115_0
	{
		public GillaParty <>4__this; //Field offset: 0x10
		public string function; //Field offset: 0x18
		public string name; //Field offset: 0x20
		public string id; //Field offset: 0x28

		public <>c__DisplayClass115_0() { }

		internal void <Send>b__0(string json) { }

		internal void <Send>b__1(string why) { }

	}

	private sealed class <>c__DisplayClass44_0
	{
		public string ringColumn; //Field offset: 0x10
		public Action<string, string, string> done; //Field offset: 0x18
		public Action<string> failed; //Field offset: 0x20

		public <>c__DisplayClass44_0() { }

		internal void <OffsetBones>b__0(GetUserDataResult rows) { }

		internal void <OffsetBones>b__1(PlayFabError cue) { }

	}

	private sealed class <>c__DisplayClass52_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass52_0() { }

		internal bool <IsMember>b__0(Member m) { }

	}

	private sealed class <>c__DisplayClass53_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass53_0() { }

		internal bool <IsInvited>b__0(Ask m) { }

	}

	private sealed class <>c__DisplayClass73_0
	{
		public Member m; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		internal bool <Take>b__0(Member w) { }

	}

	private sealed class <>c__DisplayClass73_1
	{
		public Member m; //Field offset: 0x10

		public <>c__DisplayClass73_1() { }

		internal bool <Take>b__1(Member w) { }

	}

	public class Ask
	{
		public string id; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public Ask() { }

	}

	public class Member
	{
		public string id; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public bool lead; //Field offset: 0x20

		public Member() { }

	}

	private class Reply
	{
		public string did; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string refused; //Field offset: 0x20

		public Reply() { }

	}

	public enum RoomForParty : int
	{
		Fits = null,
		Move = null,
		Tell = null,
	}

	public class State
	{
		public string leader; //Field offset: 0x10
		public string refused; //Field offset: 0x18
		public Member[] members; //Field offset: 0x20
		public Ask[] invited; //Field offset: 0x28
		public Ask[] asks; //Field offset: 0x30
		public Where at; //Field offset: 0x38
		public bool ended; //Field offset: 0x40
		public long now; //Field offset: 0x48

		public State() { }

	}

	public class Where
	{
		public bool on; //Field offset: 0x10
		public int kind; //Field offset: 0x14
		public int players; //Field offset: 0x18
		public int most; //Field offset: 0x1C
		public string code; //Field offset: 0x20

		public Where() { }

	}

	private static GillaParty instance; //Field offset: 0x0
	private static State now; //Field offset: 0x8
	public static State Preview; //Field offset: 0x10
	private static int <Version>k__BackingField; //Field offset: 0x18
	private static bool <Heard>k__BackingField; //Field offset: 0x1C
	private static string <Said>k__BackingField; //Field offset: 0x20
	private static float <SaidAt>k__BackingField; //Field offset: 0x28
	private static int <Looks>k__BackingField; //Field offset: 0x2C
	public static string TestYou; //Field offset: 0x30
	public static Action<string, Dictionary<string, object>> TestSend; //Field offset: 0x38
	private static Friend <FollowedTo>k__BackingField; //Field offset: 0x40
	public static Action<Friend> TestJoin; //Field offset: 0x48
	public static Action TestMove; //Field offset: 0x50
	private static int <Moves>k__BackingField; //Field offset: 0x58
	private bool busy; //Field offset: 0x20
	private bool started; //Field offset: 0x21
	private bool wasWatched; //Field offset: 0x22
	private float nextLook; //Field offset: 0x24
	private float watchedAt; //Field offset: 0x28
	private float aliveAt; //Field offset: 0x2C
	private float followedAt; //Field offset: 0x30
	private string followed; //Field offset: 0x38
	private readonly Queue<ValueTuple<string, string, string, Nullable<bool>>> waiting; //Field offset: 0x40
	private readonly HashSet<string> askSeen; //Field offset: 0x48
	private float noRoomSince; //Field offset: 0x50
	private float movedAt; //Field offset: 0x54
	private string leadRoom; //Field offset: 0x58
	private bool told; //Field offset: 0x60
	private readonly List<string> movedFor; //Field offset: 0x68
	private readonly Dictionary<string, float> notComing; //Field offset: 0x70

	public static bool Busy
	{
		 get { } //Length: 268
	}

	public static Friend FollowedTo
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool Heard
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool InParty
	{
		 get { } //Length: 108
	}

	public static string LeaderName
	{
		 get { } //Length: 204
	}

	public static bool Leading
	{
		 get { } //Length: 152
	}

	public static int Looks
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int Moves
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static State Now
	{
		 get { } //Length: 120
	}

	public static string Said
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static float SaidAt
	{
		 get { } //Length: 88
		private set { } //Length: 100
	}

	public static int Version
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static bool WantsOwnRoom
	{
		 get { } //Length: 152
	}

	public static bool WithLeader
	{
		 get { } //Length: 156
	}

	public static string You
	{
		 get { } //Length: 204
	}

	private static GillaParty() { }

	public GillaParty() { }

	private void <Look>b__72_0(string json) { }

	private void <Look>b__72_1(string why) { }

	private void Alive(float t) { }

	public static void Answer(string leaderId, string name, bool yes) { }

	private static bool ApeHere(string id) { }

	private static void Do(string function, string id, string name, Nullable<bool> yes) { }

	private void Follow(float t) { }

	public static void FollowForTest(float t) { }

	private static void Forget() { }

	public static bool get_Busy() { }

	public static Friend get_FollowedTo() { }

	public static bool get_Heard() { }

	public static bool get_InParty() { }

	public static string get_LeaderName() { }

	public static bool get_Leading() { }

	public static int get_Looks() { }

	public static int get_Moves() { }

	public static State get_Now() { }

	public static string get_Said() { }

	public static float get_SaidAt() { }

	public static int get_Version() { }

	public static bool get_WantsOwnRoom() { }

	public static bool get_WithLeader() { }

	public static string get_You() { }

	public static void Invite(string id, string name) { }

	public static bool IsInvited(string id) { }

	public static bool IsMember(string id) { }

	public static void Kick(string id, string name) { }

	private void Lead(float t) { }

	public static void LeadForTest(float t, string room, bool isPublic, int places, int taken, int apes, bool open) { }

	private void LeadIn(float t, string room, bool isPublic, int places, int taken, int apes, bool open) { }

	public static void Leave() { }

	private void Look() { }

	private static void Make() { }

	private float NextEvery() { }

	private static void Notice(string title, string line, int hand = null) { }

	private static void Nudge(string id) { }

	private static int OthersOnline(float t, Func<string, bool> skip, List<string> into = null) { }

	private static string Outcome(string function, Reply a, string name) { }

	public static void Refresh() { }

	public static void ResetFollowForTest() { }

	public static void ResetLeadForTest() { }

	public static RoomForParty RoomFor(int missing, int free, bool open, bool isPublic) { }

	private static void Say(string what) { }

	private void Send(string function, string id, string name, Nullable<bool> yes) { }

	private static void set_FollowedTo(Friend value) { }

	private static void set_Heard(bool value) { }

	private static void set_Looks(int value) { }

	private static void set_Moves(int value) { }

	private static void set_Said(string value) { }

	private static void set_SaidAt(float value) { }

	private static void set_Version(int value) { }

	private static string Sig(State s) { }

	private void Take(State s) { }

	public static void TakeForTest(State s) { }

	private void Update() { }

	public static void Watched() { }

	private static string Who(string name) { }

}

