//Type is in global namespace

public class MonsterDirector : MonoBehaviour
{
	public class Entry
	{
		public string name; //Field offset: 0x10
		[Tooltip("Its button on the stands.")]
		public string label; //Field offset: 0x18
		public GameObject prefab; //Field offset: 0x20
		[Tooltip("Its eyes' height standing, at the size it's played (m): a monster player's view is put here.")]
		public float eyeHeight; //Field offset: 0x28
		[Tooltip("How far it reaches from its shoulder, at the size it's played (m).")]
		public float reach; //Field offset: 0x2C
		public float walkSpeed; //Field offset: 0x30
		public float runSpeed; //Field offset: 0x34
		[Tooltip("Played by a player: moves on the thumbstick (it has legs) - else it crawls on its arms, the ape's way, at its size.")]
		public bool legs; //Field offset: 0x38
		[Tooltip("Played by a player: picks players up (and tears them apart) - else it kills with a touch.")]
		public bool grabs; //Field offset: 0x39
		[Tooltip("Its body without its head, neck, jaw and eyes, for the player wearing it: their eyes are in its head (baked by Build Monster Prefabs - an imported mesh can't be cut at runtime on the Quest).")]
		public Mesh firstPersonMesh; //Field offset: 0x40
		[Tooltip("Which way each palm faces, in its hand bone's own space (left, right): its fingers curl toward it, and a player's hands turn the monster's to their controllers by it.")]
		public Vector3 palmL; //Field offset: 0x48
		[Tooltip("Which way each palm faces, in its hand bone's own space (left, right): its fingers curl toward it, and a player's hands turn the monster's to their controllers by it.")]
		public Vector3 palmR; //Field offset: 0x54
		[Tooltip("Its body is held up by its arms alone (legless, nothing else on the floor: the Grinner). Played, you're sized to its arms, not its eyes, so its hands reach yours, and its body hangs from your head, its eyes on yours as you crouch or rise.")]
		public bool hangs; //Field offset: 0x60
		[Tooltip("Played by a player: it goes on its arms and its arms are always theirs. It never walks or gallops by itself, and its stomps are their hands coming down on the floor, not its animation's.")]
		public bool onArms; //Field offset: 0x61
		[Tooltip("Its size played by a player, against the one that hunts you, which stays as it is (the user, 2026-11-03: \"can you make the grinner smaller when you're the monster?\"). eyeHeight and reach are at this size.")]
		public float playedSize; //Field offset: 0x64
		[Tooltip("On GILLA-LAB's MONSTERS tab, to pick as the one you are when you're BE THE MONSTER's monster (MonsterChoice; the user, 2026-11-13: \"make a new section on gilla lab called monsters and show the different monster models you can play as as if they were a cosmetic\").")]
		public bool choosable; //Field offset: 0x68
		[Tooltip("Played, its elbows are a true hinge (MonsterAvatar.HingeReach): its forearm only ever turns against its upper arm about the elbow's own hinge, never twisting or bending sideways there (the robot, its forearm's elbow block one, and the Pickaxe; the user, 2026-11-14: \"make sure elbow bends at elbow\", and of the rest, \"the grinner is fine so only whatever other monster needs it\").")]
		public bool hingeArms; //Field offset: 0x69

		public Entry() { }

	}

	private const float CheckEvery = null; //Field offset: 0x0
	private const float Margin = null; //Field offset: 0x0
	private const float FallBelow = null; //Field offset: 0x0
	private const int MostEach = null; //Field offset: 0x0
	public static float LostAfter; //Field offset: 0x0
	public static float DeadTooLong; //Field offset: 0x4
	public static float FallbackAfter; //Field offset: 0x8
	public static float FallbackStagger; //Field offset: 0xC
	private static readonly Dictionary<string, float> deadTill; //Field offset: 0x10
	public Spawn[] spawns; //Field offset: 0x20
	[Tooltip("One killed (by dynamite: MonsterBrain.Blasted) is back on its spot this long after (s).")]
	public float backAfter; //Field offset: 0x28
	private readonly List<GameObject> local; //Field offset: 0x30
	private readonly Dictionary<string, int> inRoom; //Field offset: 0x38
	private readonly Dictionary<MonsterNet, float> lostSince; //Field offset: 0x40
	private readonly Dictionary<MonsterNet, float> deadSince; //Field offset: 0x48
	private readonly HashSet<string> takenOut; //Field offset: 0x50
	private readonly Dictionary<int, float> missingSince; //Field offset: 0x58
	private float offlineFor; //Field offset: 0x60
	private float nextCheck; //Field offset: 0x64
	private float joinedAt; //Field offset: 0x68
	private float fallbackQuietTill; //Field offset: 0x6C
	private NetworkRunner joinedRunner; //Field offset: 0x70
	private bool toldNoMaster; //Field offset: 0x78
	private bool lookedForArea; //Field offset: 0x79
	private bool haveArea; //Field offset: 0x7A
	private bool toldCrowded; //Field offset: 0x7B
	private Bounds baseArea; //Field offset: 0x7C

	private static MonsterDirector() { }

	public MonsterDirector() { }

	private static bool AnyLive() { }

	private bool Area(out Bounds area) { }

	private void ClearLocal() { }

	private void Fallback(NetworkRunner runner) { }

	private static bool Finite(float f) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static void Killed(string name) { }

	private static string Kind(MonsterNet m) { }

	private string LostWhy(MonsterNet m, float now) { }

	private float LowestSpot() { }

	private void MakeMissing(NetworkRunner runner) { }

	private static bool Master(NetworkRunner runner) { }

	private static void Prune(Dictionary<MonsterNet, float> since) { }

	private static int Rank(NetworkRunner runner) { }

	private bool SpawnOne(NetworkRunner runner, Spawn s) { }

	private void TakeOutLost(NetworkRunner runner) { }

	private void Update() { }

}

