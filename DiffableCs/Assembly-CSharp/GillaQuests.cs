//Type is in global namespace

public static class GillaQuests
{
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

	private class Watcher : MonoBehaviour
	{

		public Watcher() { }

		private void Update() { }

	}

	public static readonly Quest[] Pool; //Field offset: 0x0
	private static readonly int[] Repurposed; //Field offset: 0x8
	private static Action Changed; //Field offset: 0x10
	private static Action<int, int, int> Claimed; //Field offset: 0x18
	private static int day; //Field offset: 0x20
	private static readonly Quest[] today; //Field offset: 0x28
	private static readonly int[] progress; //Field offset: 0x30
	private static readonly bool[] claimed; //Field offset: 0x38
	private static float lastSave; //Field offset: 0x40
	private static bool unsaved; //Field offset: 0x44

	public static event Action Changed
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static event Action<int, int, int> Claimed
	{
		 add { } //Length: 244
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

	public static void add_Changed(Action value) { }

	public static void add_Claimed(Action<int, int, int> value) { }

	public static void Adopt(int serverDay, int[] claimedPool) { }

	public static int Claim(int i) { }

	public static bool ClaimedAt(int i) { }

	public static bool DoneAt(int i) { }

	public static void Flush() { }

	private static void Forget() { }

	public static int get_Day() { }

	public static TimeSpan get_UntilNew() { }

	private static void Load() { }

	private static void Pick(Quest[] into, int d, bool withRetired) { }

	public static int ProgressAt(int i) { }

	public static Quest QuestAt(int i) { }

	public static void remove_Changed(Action value) { }

	public static void remove_Claimed(Action<int, int, int> value) { }

	public static void Report(Stat stat, int amount = null) { }

	private static bool Retired(Quest q) { }

	private static void Save() { }

}

