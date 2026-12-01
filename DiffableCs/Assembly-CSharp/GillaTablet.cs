//Type is in global namespace

public class GillaTablet : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<GillaStrands> <>9__50_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Between>b__50_0(GillaStrands s) { }

	}

	private static readonly int MapId; //Field offset: 0x0
	private static readonly int CellsId; //Field offset: 0x4
	private static readonly int CellId; //Field offset: 0x8
	private static readonly int RangeId; //Field offset: 0xC
	private static readonly int AspectId; //Field offset: 0x10
	private static readonly int PowerId; //Field offset: 0x14
	private static readonly int CentreId; //Field offset: 0x18
	private static readonly int UpId; //Field offset: 0x1C
	private static readonly int DotsId; //Field offset: 0x20
	private static readonly int DotCountId; //Field offset: 0x24
	private static readonly List<MonsterBrain> monsters; //Field offset: 0x28
	private static float monstersFoundAt; //Field offset: 0x30
	public GillaItem item; //Field offset: 0x20
	public Renderer model; //Field offset: 0x28
	public int screenSlot; //Field offset: 0x30
	public Transform screenMid; //Field offset: 0x38
	public Material mapMaterial; //Field offset: 0x40
	public float cellSize; //Field offset: 0x48
	public float range; //Field offset: 0x4C
	public float aspect; //Field offset: 0x50
	public float wakeWithin; //Field offset: 0x54
	public float above; //Field offset: 0x58
	public float below; //Field offset: 0x5C
	public float wallHeight; //Field offset: 0x60
	public float refreshAfter; //Field offset: 0x64
	public float otherFloor; //Field offset: 0x68
	private Material screen; //Field offset: 0x70
	private Texture2D map; //Field offset: 0x78
	private readonly Color32[] pixels; //Field offset: 0x80
	private readonly Vector2Int[] cellOf; //Field offset: 0x88
	private readonly float[] seenAt; //Field offset: 0x90
	private readonly float[] floorWas; //Field offset: 0x98
	private readonly bool[] filled; //Field offset: 0xA0
	private NativeArray<RaycastCommand> commands; //Field offset: 0xA8
	private NativeArray<RaycastHit> hits; //Field offset: 0xB8
	private JobHandle job; //Field offset: 0xC8
	private bool running; //Field offset: 0xD8
	private bool dirty; //Field offset: 0xD9
	private readonly int[] batchTexel; //Field offset: 0xE0
	private readonly Vector2Int[] batchCell; //Field offset: 0xE8
	private int batchCount; //Field offset: 0xF0
	private float batchFloor; //Field offset: 0xF4
	private float floorY; //Field offset: 0xF8
	private float lastUpload; //Field offset: 0xFC
	private float power; //Field offset: 0x100
	private bool hasFloor; //Field offset: 0x104
	private Vector2 up; //Field offset: 0x108
	private readonly Vector4[] dots; //Field offset: 0x110
	private int mask; //Field offset: 0x118

	private static GillaTablet() { }

	public GillaTablet() { }

	private void <Dots>g__Add|60_0(Vector3 at, int kind, ref <>c__DisplayClass60_0 unnamed_param_2) { }

	private void Awake() { }

	private void Dots() { }

	private void FindFloor() { }

	private void Look() { }

	private void OnDestroy() { }

	private void Take() { }

	private void Turn() { }

	private void Update() { }

	private static int Wrap(int i) { }

}

