//Type is in global namespace

public class GillaFriends : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UpdateUserDataResult> <>9__84_0; //Field offset: 0x8
		public static Action<UpdateUserTitleDisplayNameResult> <>9__84_2; //Field offset: 0x10
		public static Action<PlayFabError> <>9__84_3; //Field offset: 0x18
		public static Action<UpdateUserDataResult> <>9__85_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <Presence>b__85_0(UpdateUserDataResult _) { }

		internal void <SaveName>b__84_0(UpdateUserDataResult _) { }

		internal void <SaveName>b__84_2(UpdateUserTitleDisplayNameResult _) { }

		internal void <SaveName>b__84_3(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_2
	{
		public Vector3 push; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x1C
		public <>c__DisplayClass36_0 CS$<>8__locals2; //Field offset: 0x28

		public <>c__DisplayClass36_2() { }

		internal void <Resolve>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass64_0() { }

		internal bool <IsBlocked>b__0(Person p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass65_0() { }

		internal bool <IsFriend>b__0(Friend f) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass66_0() { }

		internal bool <AsksYou>b__0(Person p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass67_0() { }

		internal bool <YouAsked>b__0(Person p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		public GillaFriends <>4__this; //Field offset: 0x10
		public bool quick; //Field offset: 0x18

		public <>c__DisplayClass82_0() { }

		internal void <Look>b__0(string json) { }

		internal void <Look>b__1(string why) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		public Person p; //Field offset: 0x10

		public <>c__DisplayClass83_0() { }

		internal bool <Take>b__0(Person q) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_1
	{
		public Friend f; //Field offset: 0x10

		public <>c__DisplayClass83_1() { }

		internal bool <Take>b__1(Friend q) { }

		internal bool <Take>b__2(Person q) { }

	}

	public class Friend
	{
		public string id; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string code; //Field offset: 0x20
		public bool on; //Field offset: 0x28
		public bool known; //Field offset: 0x29
		public int kind; //Field offset: 0x2C
		public int players; //Field offset: 0x30
		public int most; //Field offset: 0x34

		public Friend() { }

	}

	public class News
	{
		public long t; //Field offset: 0x10
		public string k; //Field offset: 0x18
		public string id; //Field offset: 0x20
		public string n; //Field offset: 0x28

		public News() { }

	}

	public class Person
	{
		public string id; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public Person() { }

	}

	private class Reply
	{
		public string did; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public string refused; //Field offset: 0x20

		public Reply() { }

	}

	public class State
	{
		public Friend[] friends; //Field offset: 0x10
		public Person[] asking; //Field offset: 0x18
		public Person[] asked; //Field offset: 0x20
		public Person[] blocked; //Field offset: 0x28
		public News[] inbox; //Field offset: 0x30
		public int page; //Field offset: 0x38
		public int pages; //Field offset: 0x3C
		public long now; //Field offset: 0x40
		public string refused; //Field offset: 0x48

		public State() { }

	}

	private const float PresenceEvery = null; //Field offset: 0x0
	private static GillaFriends instance; //Field offset: 0x0
	private const string SeenKey = null; //Field offset: 0x0
	private const string BlockedKey = null; //Field offset: 0x0
	private const string OfflineKey = null; //Field offset: 0x0
	private const float JustAsked = null; //Field offset: 0x0
	private const float WatchedFor = null; //Field offset: 0x0
	private const float QuickEvery = null; //Field offset: 0x0
	private const float LookEvery = null; //Field offset: 0x0
	private const float JoinGivesUp = null; //Field offset: 0x0
	private static HashSet<string> blocked; //Field offset: 0x8
	private static State now; //Field offset: 0x10
	public static State Preview; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <Heard>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static string <Problem>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static string <Said>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static float <SaidAt>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static int <Looks>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private static string <LastNotice>k__BackingField; //Field offset: 0x40
	private bool busy; //Field offset: 0x20
	private bool wasWatched; //Field offset: 0x21
	private float nextLook; //Field offset: 0x24
	private float nextPresence; //Field offset: 0x28
	private float watchedAt; //Field offset: 0x2C
	private float lastLookAt; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"function", "id", "name", "yes"})]
	private readonly Queue<ValueTuple<string, string, string, Nullable<bool>>> waiting; //Field offset: 0x38
	private string nameSaid; //Field offset: 0x40
	private int page; //Field offset: 0x48
	private string presenceSaid; //Field offset: 0x50
	private Friend joining; //Field offset: 0x58
	private Lobby fromKind; //Field offset: 0x60
	private string fromCode; //Field offset: 0x68
	private float joinAsked; //Field offset: 0x70

	public static bool Busy
	{
		 get { } //Length: 204
	}

	public static bool Heard
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string LastNotice
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static int Looks
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static State Now
	{
		 get { } //Length: 120
	}

	public static bool Offline
	{
		 get { } //Length: 84
		 set { } //Length: 324
	}

	public static string Problem
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string Said
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static float SaidAt
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 100
	}

	private static long Seen
	{
		 get { } //Length: 132
	}

	public static int Unseen
	{
		 get { } //Length: 184
	}

	private static GillaFriends() { }

	public GillaFriends() { }

	[CompilerGenerated]
	private void <Presence>b__85_1(PlayFabError error) { }

	[CompilerGenerated]
	private void <SaveName>b__84_1(PlayFabError error) { }

	public static void Answer(string id, string name, bool yes) { }

	public static void Ask(string id, string name) { }

	public static bool AsksYou(string id) { }

	public static void Block(string id, string name) { }

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Boot() { }

	public static void Cancel(string id, string name) { }

	private static void Do(string function, string id, string name, Nullable<bool> yes) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static bool get_Busy() { }

	[CompilerGenerated]
	public static bool get_Heard() { }

	[CompilerGenerated]
	public static string get_LastNotice() { }

	[CompilerGenerated]
	public static int get_Looks() { }

	public static State get_Now() { }

	public static bool get_Offline() { }

	[CompilerGenerated]
	public static string get_Problem() { }

	[CompilerGenerated]
	public static string get_Said() { }

	[CompilerGenerated]
	public static float get_SaidAt() { }

	private static long get_Seen() { }

	public static int get_Unseen() { }

	public static bool IsBlocked(string id) { }

	public static bool IsFriend(string id) { }

	public static void Join(Friend f) { }

	private void Joins(float t) { }

	public static string Line(News news) { }

	private static void LoadBlocked() { }

	private void Look(bool quick) { }

	public static void MarkSeen() { }

	private static void Notice(string title, string line) { }

	private static void Nudge(string id) { }

	private static string Outcome(string function, Reply a, string name) { }

	private void Presence(float t) { }

	public static void Refresh() { }

	public static void Remove(string id, string name) { }

	private static void SaveBlocked() { }

	private void SaveName() { }

	private static void Say(string what) { }

	private void Send(string function, string id, string name, Nullable<bool> yes) { }

	[CompilerGenerated]
	private static void set_Heard(bool value) { }

	[CompilerGenerated]
	private static void set_LastNotice(string value) { }

	[CompilerGenerated]
	private static void set_Looks(int value) { }

	public static void set_Offline(bool value) { }

	[CompilerGenerated]
	private static void set_Problem(string value) { }

	[CompilerGenerated]
	private static void set_Said(string value) { }

	[CompilerGenerated]
	private static void set_SaidAt(float value) { }

	private void Take(State s, bool quick) { }

	public static void TakeForTest(State s) { }

	public static void Unblock(string id, string name) { }

	private void Update() { }

	public static void Watched() { }

	public static string Where(Friend f) { }

	public static bool YouAsked(string id) { }

}

