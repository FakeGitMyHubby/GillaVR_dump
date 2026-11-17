//Type is in global namespace

public class PocketBlackHole : MonoBehaviour, T1
{
	private static PocketBlackHole prefab; //Field offset: 0x0
	private static readonly List<BlackHoleFlight> flying; //Field offset: 0x8
	[Tooltip("The floating ball: bobs where it's worn.")]
	public Transform orb; //Field offset: 0x20
	[Tooltip("Its ring: spins.")]
	public Transform ring; //Field offset: 0x28
	[Tooltip("What opens where it lands (BlackHoleField).")]
	public GameObject field; //Field offset: 0x30
	[Tooltip("Let go faster than this (m/s) and it's thrown.")]
	public float throwSpeed; //Field offset: 0x38
	public AudioClip[] throws; //Field offset: 0x40
	public AudioClip[] opens; //Field offset: 0x48
	public AudioClip[] bursts; //Field offset: 0x50
	[Tooltip("The hum while it's open.")]
	public AudioClip hum; //Field offset: 0x58
	private bool live; //Field offset: 0x60
	private Vector3 orbRest; //Field offset: 0x64
	private float phase; //Field offset: 0x70

	private static PocketBlackHole() { }

	public PocketBlackHole() { }

	private void Awake() { }

	private static Entry Entry(PocketBlackHole look) { }

	private static void Launch(PocketBlackHole look, Vector3 from, Vector3 velocity, NetworkApe by, float size) { }

	public bool LetGo(Vector3 velocity) { }

	public void Live() { }

	public static void Open(NetworkApe by, Vector3 at) { }

	private static PocketBlackHole Prefab() { }

	public static void ShowThrow(NetworkApe by, Vector3 from, Vector3 velocity, float size) { }

	public void Taken(int h) { }

	private void Update() { }

}

