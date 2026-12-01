//Type is in global namespace

public class MonsterDirector : MonoBehaviour
{
	public enum Vouch : byte
	{
		CantCheck = null,
		NotKnown = null,
		No = null,
		Yes = null,
	}

	public static float LostAfter; //Field offset: 0x0
	public static float DeadTooLong; //Field offset: 0x4
	public static float FallbackAfter; //Field offset: 0x8
	public static float FallbackStagger; //Field offset: 0xC
	private static readonly Dictionary<string, float> deadTill; //Field offset: 0x10
	public Spawn[] spawns; //Field offset: 0x20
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

	public static bool BackLater(string kind) { }

	private void ClearLocal() { }

	private void Fallback(NetworkRunner runner) { }

	private static bool Finite(float f) { }

	private static void Forget() { }

	public static void Killed(string name) { }

	private static string Kind(MonsterNet m) { }

	public static string KindOf(MonsterNet m) { }

	private string LostWhy(MonsterNet m, float now) { }

	private float LowestSpot() { }

	private void MakeMissing(NetworkRunner runner) { }

	private static bool Master(NetworkRunner runner) { }

	public static int MostOf(string kind) { }

	private static void Prune(Dictionary<MonsterNet, float> since) { }

	private static int Rank(NetworkRunner runner) { }

	private bool SpawnOne(NetworkRunner runner, Spawn s) { }

	public static int SpotsOf(string kind) { }

	private void TakeOutLost(NetworkRunner runner) { }

	private static void TakeOutRefused(NetworkRunner runner) { }

	private void Update() { }

}

