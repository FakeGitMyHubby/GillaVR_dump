//Type is in global namespace

public class GillaBlast : MonoBehaviour
{
	private const int TrapWounds = null; //Field offset: 0x0
	private const float ShownOver = null; //Field offset: 0x0
	private const int ShownAtOnce = null; //Field offset: 0x0
	private static readonly int AgeId; //Field offset: 0x0
	private const int Thrown = null; //Field offset: 0x0
	public const int Solid = null; //Field offset: 0x0
	private const int HeadCrushWounds = null; //Field offset: 0x0
	private static readonly int TurnId; //Field offset: 0x4
	private static readonly ProfilerMarker BlastMark; //Field offset: 0x8
	private static int shownLately; //Field offset: 0x10
	private static float shownFrom; //Field offset: 0x14
	[Header("Reach (m)")]
	[Tooltip("Anyone this near is blown apart: every wound, both arms off, dead, their body thrown.")]
	public float killRadius; //Field offset: 0x20
	[Tooltip("...this near, wounded (two of the punch's wounds within half way out from killRadius, else one) and thrown.")]
	public float hurtRadius; //Field offset: 0x24
	[Tooltip("...this near, thrown; the monsters hurt; things lying about thrown too.")]
	public float throwRadius; //Field offset: 0x28
	[Tooltip("How fast it throws you: at throwRadius, and at its heart (m/s).")]
	public Vector2 throwSpeed; //Field offset: 0x2C
	[Tooltip("How fast it throws the things lying about at its heart (m/s; nothing at throwRadius).")]
	public float thingSpeed; //Field offset: 0x34
	[Tooltip("A monster's harm (MonsterBrain.health): all of it out to half monsterRadius, falling off to nothing at monsterRadius (Animal Company's falloff).")]
	public float monsterDamage; //Field offset: 0x38
	public float monsterRadius; //Field offset: 0x3C
	[Tooltip("How hard it shoves a monster at its heart (m/s).")]
	public float monsterShove; //Field offset: 0x40
	[Tooltip("Its buzz in your hands reaches this far (m).")]
	public float feltRadius; //Field offset: 0x44
	[Header("Look")]
	[Tooltip("The explosion's cubes: Gilla/VoxelFx moves, colours and thins them out by how old this tells it it is.")]
	public MeshRenderer voxels; //Field offset: 0x48
	[Tooltip("They're all gone by this long after it goes off (s), and it isn't drawn after that.")]
	public float voxelSeconds; //Field offset: 0x50
	[Tooltip("The flash's light: from flashDelay, its brightness (times its own) over flashSeconds while its reach grows out to flashRange.")]
	public Light flash; //Field offset: 0x58
	public AnimationCurve flashCurve; //Field offset: 0x60
	public float flashDelay; //Field offset: 0x68
	public float flashSeconds; //Field offset: 0x6C
	public float flashRange; //Field offset: 0x70
	[Tooltip("The bang (one at random), heard far off.")]
	public AudioSource boom; //Field offset: 0x78
	public AudioClip[] booms; //Field offset: 0x80
	[Tooltip("Gone after this long (s): once the bang's died away.")]
	public float lasts; //Field offset: 0x88
	private float t; //Field offset: 0x8C
	private float flashMax; //Field offset: 0x90
	private MaterialPropertyBlock block; //Field offset: 0x98

	private static GillaBlast() { }

	public GillaBlast() { }

	public static void CrushDummy(GillaDummy d, Vector3 from, Vector3 velocity) { }

	public static void CrushYou(Vector3 from, Vector3 velocity) { }

	public static void Go(GillaBlast prefab, Vector3 at, Vector3 seen) { }

	public static void HeadCrushDummy(GillaDummy d, Vector3 head, Vector3 from) { }

	public static void HeadCrushYou(Vector3 head, Vector3 from) { }

	private void HitDummies(Vector3 at) { }

	private void HitMonsters(Vector3 at) { }

	private void HitThings(Vector3 at) { }

	private void HitYou(Vector3 at) { }

	private static void PlaceWounds(GillaWounds wounds, Vector3 middle, Vector3 at, int many, float size, Action<GoreSection, Vector3> put) { }

	private void Rumble(Vector3 at) { }

	private void Start() { }

	public static void TrapDummy(GillaDummy d, Vector3 from) { }

	public static void TrapYou(Vector3 from) { }

	private void Update() { }

	private static void Wound(Vector3 middle, Vector3 at, int many, bool dies) { }

}

