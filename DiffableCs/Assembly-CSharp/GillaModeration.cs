//Type is in global namespace

public class GillaModeration : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__94_0; //Field offset: 0x8
		public static Func<float> <>9__94_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__121_0() { }

		internal float <.cctor>b__121_1() { }

		internal bool <Forget>b__94_0() { }

		internal float <Forget>b__94_1() { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass114_0
	{
		public Dictionary<string, string> values; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass117_0
	{
		public Action<Dictionary<string, string>> done; //Field offset: 0x10
		public Action<string> failed; //Field offset: 0x18

		public <>c__DisplayClass117_0() { }

		internal void <ReadFromPlayFab>b__0(GetUserDataResult result) { }

		internal void <ReadFromPlayFab>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass119_0
	{
		public Action<long> done; //Field offset: 0x10
		public Action<string> failed; //Field offset: 0x18

		public <>c__DisplayClass119_0() { }

		internal void <TimeFromPlayFab>b__0(GetTimeResult result) { }

		internal void <TimeFromPlayFab>b__1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass139_0
	{
		public PlayerRef p; //Field offset: 0x10
		public Func<PlayerRef, bool> dueOf; //Field offset: 0x18

		public <>c__DisplayClass139_0() { }

		internal bool <OthersTurnOf>b__0(PlayerRef q) { }

	}

	public const string MuteKey = null; //Field offset: 0x0
	public const float ClosedEvery = null; //Field offset: 0x0
	public const float ClosedJitter = null; //Field offset: 0x0
	private const string RoomKickPrefsKey = null; //Field offset: 0x0
	private const string KickPrefsKey = null; //Field offset: 0x0
	public const string ClosedFrom = null; //Field offset: 0x0
	public static float RemindEvery; //Field offset: 0x0
	public const float ClockRetry = null; //Field offset: 0x0
	public const float CheckEvery = null; //Field offset: 0x0
	public const string RoomKickWhyKey = null; //Field offset: 0x0
	private const string PrefsKey = null; //Field offset: 0x0
	public const string RoomKickKey = null; //Field offset: 0x0
	public const string MuteWhyKey = null; //Field offset: 0x0
	public const string BanKey = null; //Field offset: 0x0
	public const string RoomKickFromKey = null; //Field offset: 0x0
	public const string BanWhyKey = null; //Field offset: 0x0
	public const string Tag = null; //Field offset: 0x0
	public const string ClosedCodesKey = null; //Field offset: 0x0
	public const string KickKey = null; //Field offset: 0x0
	public const string KickWhyKey = null; //Field offset: 0x0
	public const string Forever = null; //Field offset: 0x0
	public static float TalkLevel; //Field offset: 0x4
	public static float BanRemindEvery; //Field offset: 0x8
	private static GillaModeration instance; //Field offset: 0x10
	private static bool silenced; //Field offset: 0x18
	[CompilerGenerated]
	private static long <MuteUntil>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static string <MuteWhy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static long <KickUntil>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static string <KickWhy>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static string <RoomKickFrom>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private static long <RoomKickUntil>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private static string <RoomKickWhy>k__BackingField; //Field offset: 0x50
	public static Func<string, bool> KeptOut; //Field offset: 0x58
	private static bool keptOutByClose; //Field offset: 0x60
	private static bool keptOutByAvoid; //Field offset: 0x61
	private static readonly Dictionary<string, float> avoided; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"until", "why"})]
	private static readonly Dictionary<string, ValueTuple<long, string>> closed; //Field offset: 0x70
	private static readonly Regex ClosedEntry; //Field offset: 0x78
	public static Action<Action<string>, Action<string>> ReadClosed; //Field offset: 0x80
	public static Action<Action<Dictionary<string, string>>, Action<string>> Read; //Field offset: 0x88
	public static Func<bool> Reading; //Field offset: 0x90
	public static Action<Action<long>, Action<string>> AskTime; //Field offset: 0x98
	public static Func<float> Loudness; //Field offset: 0xA0
	private static bool synced; //Field offset: 0xA8
	private static double serverAt; //Field offset: 0xB0
	private static double realAt; //Field offset: 0xB8
	private static readonly string[] Keys; //Field offset: 0xC0
	private bool closedAsking; //Field offset: 0x20
	private float nextClosed; //Field offset: 0x24
	private string closedLeft; //Field offset: 0x28
	private bool asking; //Field offset: 0x30
	private bool askingTime; //Field offset: 0x31
	private bool told; //Field offset: 0x32
	private bool banTold; //Field offset: 0x33
	private bool wasKicked; //Field offset: 0x34
	private bool kickTold; //Field offset: 0x35
	private float nextCheck; //Field offset: 0x38
	private float nextTime; //Field offset: 0x3C
	private float toldAt; //Field offset: 0x40
	private float banToldAt; //Field offset: 0x44
	private float kickToldAt; //Field offset: 0x48

	public static bool ClockSynced
	{
		 get { } //Length: 88
	}

	public static bool Kicked
	{
		 get { } //Length: 148
	}

	public static long KickUntil
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static string KickWhy
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static long MuteUntil
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static string MuteWhy
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string RoomKickFrom
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static long RoomKickUntil
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static string RoomKickWhy
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static long ServerNowMs
	{
		 get { } //Length: 244
	}

	public static bool Silenced
	{
		 get { } //Length: 96
	}

	private static GillaModeration() { }

	public GillaModeration() { }

	[CompilerGenerated]
	private void <Check>b__114_0(Dictionary<string, string> values) { }

	[CompilerGenerated]
	private void <Check>b__114_1(string error) { }

	[CompilerGenerated]
	internal static string <Check>g__Of|114_2(string key, ref <>c__DisplayClass114_0 unnamed_param_1) { }

	[CompilerGenerated]
	private void <SyncClock>b__115_0(long ms) { }

	[CompilerGenerated]
	private void <SyncClock>b__115_1(string error) { }

	[CompilerGenerated]
	private void <WatchClosed>b__75_0(string json) { }

	[CompilerGenerated]
	private void <WatchClosed>b__75_1(string why) { }

	public static void Avoid(string room, float seconds) { }

	public static bool Avoided(string room) { }

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Boot() { }

	private void Check() { }

	public static void CheckNow() { }

	public static bool ClosedNow(string code, out long until, out string why) { }

	public static string CodeOf(string room) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static bool get_ClockSynced() { }

	public static bool get_Kicked() { }

	[CompilerGenerated]
	public static long get_KickUntil() { }

	[CompilerGenerated]
	public static string get_KickWhy() { }

	[CompilerGenerated]
	public static long get_MuteUntil() { }

	[CompilerGenerated]
	public static string get_MuteWhy() { }

	[CompilerGenerated]
	public static string get_RoomKickFrom() { }

	[CompilerGenerated]
	public static long get_RoomKickUntil() { }

	[CompilerGenerated]
	public static string get_RoomKickWhy() { }

	public static long get_ServerNowMs() { }

	public static bool get_Silenced() { }

	private static bool KeptOutOfKickedRoom(string room) { }

	public static string Left(long ms) { }

	public static void LoadSaved() { }

	public static float NextClosedRead(float now, bool first) { }

	private static void ReadClosedFromPlayFab(Action<string> done, Action<string> failed) { }

	private static void ReadFromPlayFab(Action<Dictionary<string, string>> done, Action<string> failed) { }

	public static void ResyncClock() { }

	private static void Save() { }

	private static void SaveKick() { }

	private static void SaveRoomKick() { }

	public static void SayKeptOut() { }

	[CompilerGenerated]
	private static void set_KickUntil(long value) { }

	[CompilerGenerated]
	private static void set_KickWhy(string value) { }

	[CompilerGenerated]
	private static void set_MuteUntil(long value) { }

	[CompilerGenerated]
	private static void set_MuteWhy(string value) { }

	[CompilerGenerated]
	private static void set_RoomKickFrom(string value) { }

	[CompilerGenerated]
	private static void set_RoomKickUntil(long value) { }

	[CompilerGenerated]
	private static void set_RoomKickWhy(string value) { }

	private void SyncClock() { }

	public static void TakeClosed(string json) { }

	private void Tell() { }

	private void TellBan() { }

	private void TellKick() { }

	private static void TellRoomKick(string top) { }

	private static void TimeFromPlayFab(Action<long> done, Action<string> failed) { }

	public static long UntilOf(string value) { }

	private void Update() { }

	public static string ValueOf(GetUserDataResult result, string key) { }

	private void WatchClosed(float now) { }

}

