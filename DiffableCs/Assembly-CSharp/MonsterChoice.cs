//Type is in global namespace

public static class MonsterChoice
{
	public class Entry
	{
		public string name; //Field offset: 0x10
		public string label; //Field offset: 0x18
		public GameObject prefab; //Field offset: 0x20
		public float eyeHeight; //Field offset: 0x28
		public float reach; //Field offset: 0x2C
		public float walkSpeed; //Field offset: 0x30
		public float runSpeed; //Field offset: 0x34
		public bool legs; //Field offset: 0x38
		public bool grabs; //Field offset: 0x39
		public Mesh firstPersonMesh; //Field offset: 0x40
		public Vector3 palmL; //Field offset: 0x48
		public Vector3 palmR; //Field offset: 0x54
		public bool hangs; //Field offset: 0x60
		public bool onArms; //Field offset: 0x61
		public float playedSize; //Field offset: 0x64
		public bool choosable; //Field offset: 0x68
		public bool hingeArms; //Field offset: 0x69
		public bool forearmRoll; //Field offset: 0x6A
		public float handScale; //Field offset: 0x6C

		public Entry() { }

	}

	private static readonly Dictionary<string, string> Needs; //Field offset: 0x0
	private static readonly Dictionary<string, string> Skus; //Field offset: 0x8
	private static readonly ValueTuple<string, int>[] AtLevel; //Field offset: 0x10
	private static readonly HashSet<string> Soon; //Field offset: 0x18
	private static readonly Dictionary<string, string> UsdOwn; //Field offset: 0x20
	private static readonly Dictionary<string, string[]> Abilities; //Field offset: 0x28
	private static readonly HashSet<string> given; //Field offset: 0x30
	public static string TestPick; //Field offset: 0x38
	public static bool TestAsPlayer; //Field offset: 0x40
	private static string pickedSaved; //Field offset: 0x48

	public static IEnumerable<string> AllSkus
	{
		 get { } //Length: 120
	}

	public static IReadOnlyList<ValueTuple<string, int>> LevelRewards
	{
		 get { } //Length: 88
	}

	public static string Picked
	{
		 get { } //Length: 252
	}

	private static MonsterChoice() { }

	public static string[] AbilitiesOf(string name) { }

	public static void Adopt(string[] owned) { }

	public static List<int> Choices() { }

	public static bool ComingSoon(string name) { }

	public static void EditorGiven(string name) { }

	public static string ForSku(string sku) { }

	public static IEnumerable<string> get_AllSkus() { }

	public static IReadOnlyList<ValueTuple<string, int>> get_LevelRewards() { }

	public static string get_Picked() { }

	public static bool Given(string name) { }

	public static bool IsChoosable(string name) { }

	private static bool IsShown(string name) { }

	public static string ItemFor(string name) { }

	public static int LevelFor(string name) { }

	public static bool Locked(int number) { }

	public static string LockLabel(int number) { }

	public static bool MayPlay(string name) { }

	public static string NameOr(string fallback) { }

	public static int NumberOf(string name) { }

	public static int NumberOr(string fallback) { }

	public static bool OthersMayShow(string name, bool choosable, bool owner, Vouch vouch) { }

	public static void Pick(string name) { }

	private static void ResetStatics() { }

	public static string SkuFor(string name) { }

	public static string UsdFor(string name) { }

	public static Vouch VouchOf(string name, bool checking, bool bound, ICollection<string> list) { }

}

