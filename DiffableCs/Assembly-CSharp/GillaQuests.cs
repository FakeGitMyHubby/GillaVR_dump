//Type is in global namespace

public static class GillaQuests
{
	private class Pull
	{
		public NetworkApe by; //Field offset: 0x10
		public bool right; //Field offset: 0x18
		public NetworkApe who; //Field offset: 0x20
		public GillaDummy dummy; //Field offset: 0x28
		public GillaCorpse body; //Field offset: 0x30
		public Dismemberment ape; //Field offset: 0x38
		public bool yours; //Field offset: 0x40
		public ApePart part; //Field offset: 0x44
		public bool middle; //Field offset: 0x48
		public Transform grip; //Field offset: 0x50
		public Transform pulling; //Field offset: 0x58
		public Transform holding; //Field offset: 0x60
		public float start; //Field offset: 0x68
		public float tears; //Field offset: 0x6C
		public Vector3 from; //Field offset: 0x70
		public Vector3 way; //Field offset: 0x7C
		public float strain; //Field offset: 0x88
		public float blend; //Field offset: 0x8C
		public float x; //Field offset: 0x90
		public float v; //Field offset: 0x94
		public bool live; //Field offset: 0x98
		public bool snapped; //Field offset: 0x99
		public int said; //Field offset: 0x9C
		public readonly List<Limb> limbs; //Field offset: 0xA0

		public Pull() { }

	}

	public enum Stat : int
	{
		Recycle = null,
		RecycleGold = null,
		RecycleDiamond = null,
		RecycleBolts = null,
		Doors = null,
		Glass = null,
		FlashlightSeconds = null,
		Stow = null,
		Metres = null,
		MonsterRound = null,
		Caught = null,
		TryOn = null,
		SplashRace = null,
	}

	public static readonly Quest[] Pool; //Field offset: 0x0
	public const int Count = null; //Field offset: 0x0
	public const int CoinsEach = null; //Field offset: 0x0
	private const string SaveKey = null; //Field offset: 0x0
	private static readonly int[] Repurposed; //Field offset: 0x8
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<int, int, int> Claimed; //Field offset: 0x18
	private static int day; //Field offset: 0x20
	private static readonly Quest[] today; //Field offset: 0x28
	private static readonly int[] progress; //Field offset: 0x30
	private static readonly bool[] claimed; //Field offset: 0x38
	private static float lastSave; //Field offset: 0x40
	private static bool unsaved; //Field offset: 0x44

	public static event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event Action<int, int, int> Claimed
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static int Day
	{
		 get { } //Length: 216
	}

	public static TimeSpan UntilNew
	{
		 get { } //Length: 152
	}

	private static GillaQuests() { }

	[CompilerGenerated]
	public static void add_Changed(Action value) { }

	[CompilerGenerated]
	public static void add_Claimed(Action<int, int, int> value) { }

	public static void Adopt(int serverDay, int[] claimedPool) { }

	public static int Claim(int i) { }

	public static bool ClaimedAt(int i) { }

	public static bool DoneAt(int i) { }

	public static void Flush() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static int get_Day() { }

	public static TimeSpan get_UntilNew() { }

	private static void Load() { }

	private static void Pick(Quest[] into, int d, bool withRetired) { }

	public static int ProgressAt(int i) { }

	public static Quest QuestAt(int i) { }

	[CompilerGenerated]
	public static void remove_Changed(Action value) { }

	[CompilerGenerated]
	public static void remove_Claimed(Action<int, int, int> value) { }

	public static void Report(Stat stat, int amount = null) { }

	private static bool Retired(Quest q) { }

	private static void Save() { }

}

