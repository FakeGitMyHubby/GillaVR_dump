//Type is in global namespace

public class GillaBlast : MonoBehaviour
{
	private static readonly int AgeId; //Field offset: 0x0
	private static readonly int TurnId; //Field offset: 0x4
	private static readonly ProfilerMarker BlastMark; //Field offset: 0x8
	private static int shownLately; //Field offset: 0x10
	private static float shownFrom; //Field offset: 0x14
	public float killRadius; //Field offset: 0x20
	public float hurtRadius; //Field offset: 0x24
	public float throwRadius; //Field offset: 0x28
	public Vector2 throwSpeed; //Field offset: 0x2C
	public float thingSpeed; //Field offset: 0x34
	public float monsterDamage; //Field offset: 0x38
	public float monsterRadius; //Field offset: 0x3C
	public float monsterShove; //Field offset: 0x40
	public float feltRadius; //Field offset: 0x44
	public MeshRenderer voxels; //Field offset: 0x48
	public float voxelSeconds; //Field offset: 0x50
	public Light flash; //Field offset: 0x58
	public AnimationCurve flashCurve; //Field offset: 0x60
	public float flashDelay; //Field offset: 0x68
	public float flashSeconds; //Field offset: 0x6C
	public float flashRange; //Field offset: 0x70
	public AudioSource boom; //Field offset: 0x78
	public AudioClip[] booms; //Field offset: 0x80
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

