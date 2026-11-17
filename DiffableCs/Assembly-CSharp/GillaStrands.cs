//Type is in global namespace

[DefaultExecutionOrder(600)]
public class GillaStrands : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public int sending; //Field offset: 0x10
		public string text; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal void <Save>b__0(UpdateUserDataResult _) { }

	}

	private struct End
	{
		public int b0; //Field offset: 0x0
		public int b1; //Field offset: 0x4
		public int b2; //Field offset: 0x8
		public float w0; //Field offset: 0xC
		public float w1; //Field offset: 0x10
		public float w2; //Field offset: 0x14
		public Vector3 p0; //Field offset: 0x18
		public Vector3 p1; //Field offset: 0x24
		public Vector3 p2; //Field offset: 0x30

	}

	private enum Kind : int
	{
		Thread = null,
		Rope = null,
		Sheet = null,
	}

	private struct Spot
	{
		public Vector3 at; //Field offset: 0x0
		public Vector3 into; //Field offset: 0xC
		public Transform on; //Field offset: 0x18
		public float room; //Field offset: 0x20
		public int vertex; //Field offset: 0x24

	}

	private class Strand
	{
		public End onA; //Field offset: 0x10
		public End onB; //Field offset: 0x4C
		public readonly Vector3[] at; //Field offset: 0x88
		public readonly Vector3[] was; //Field offset: 0x90
		public Kind kind; //Field offset: 0x98
		public float wide; //Field offset: 0x9C
		public float deep; //Field offset: 0xA0
		public float goesAt; //Field offset: 0xA4
		public float goesAfter; //Field offset: 0xA8
		public float hangsFor; //Field offset: 0xAC
		public float gone; //Field offset: 0xB0
		public float slack; //Field offset: 0xB4
		public float heavy; //Field offset: 0xB8
		public float stub; //Field offset: 0xBC
		public Vector3 drift; //Field offset: 0xC0
		public Vector3 flatWay; //Field offset: 0xCC
		public bool snapped; //Field offset: 0xD8
		public bool hidden; //Field offset: 0xD9
		public int cut; //Field offset: 0xDC
		public int sides; //Field offset: 0xE0
		public int firstVertex; //Field offset: 0xE4
		public float beadAt; //Field offset: 0xE8
		public float bead; //Field offset: 0xEC
		public float beadBig; //Field offset: 0xF0
		public float beadGrows; //Field offset: 0xF4
		public float waves; //Field offset: 0xF8
		public float phase; //Field offset: 0xFC
		public float tone; //Field offset: 0x100

		public Strand() { }

	}

	private struct Vertex
	{
		public Vector3 at; //Field offset: 0x0
		public Vector3 normal; //Field offset: 0xC
		public Color32 colour; //Field offset: 0x18
		public Vector2 uv; //Field offset: 0x1C

	}

	private const int Points = null; //Field offset: 0x0
	private const int Rings = null; //Field offset: 0x0
	private const int MostAtOnce = null; //Field offset: 0x0
	private const int MostDrops = null; //Field offset: 0x0
	private const float MostHeld = null; //Field offset: 0x0
	private const float Sink = null; //Field offset: 0x0
	public static bool On; //Field offset: 0x0
	private static readonly Color32 Dark; //Field offset: 0x4
	private static readonly Color32 Bright; //Field offset: 0x8
	private static readonly List<GillaStrands> live; //Field offset: 0x10
	private static GillaGoreAssets gore; //Field offset: 0x18
	private static readonly Dictionary<int, Vector2[]> rounds; //Field offset: 0x20
	private static readonly Dictionary<Mesh, BoneWeight[]> weightsOf; //Field offset: 0x28
	private static readonly List<Vector3> readAt; //Field offset: 0x30
	private static readonly List<Vector3> readFaces; //Field offset: 0x38
	private static readonly List<Vector2> readDown; //Field offset: 0x40
	private static readonly List<int> readTris; //Field offset: 0x48
	private static readonly Vector3[] ringAt; //Field offset: 0x50
	private static Vector3[] readWorld; //Field offset: 0x58
	private static readonly Vector3[] DropRound; //Field offset: 0x60
	private static readonly int[] DropTris; //Field offset: 0x68
	private Transform a; //Field offset: 0x20
	private Transform b; //Field offset: 0x28
	private readonly List<Vector3> rimA; //Field offset: 0x30
	private Rigidbody pulled; //Field offset: 0x38
	private Strand[] strands; //Field offset: 0x40
	private Mesh mesh; //Field offset: 0x48
	private Vertex[] verts; //Field offset: 0x50
	private readonly List<Transform> anchors; //Field offset: 0x58
	private Matrix4x4[] anchorNow; //Field offset: 0x60
	private float age; //Field offset: 0x68
	private float held; //Field offset: 0x6C
	private float size; //Field offset: 0x70
	private int left; //Field offset: 0x74
	private int dropFirst; //Field offset: 0x78
	private readonly Vector3[] dropAt; //Field offset: 0x80
	private readonly Vector3[] dropGoing; //Field offset: 0x88
	private readonly float[] dropSize; //Field offset: 0x90
	private readonly float[] dropLife; //Field offset: 0x98
	private readonly float[] dropFloor; //Field offset: 0xA0
	private readonly bool[] dropShown; //Field offset: 0xA8
	private int dropsOut; //Field offset: 0xB0

	public int Many
	{
		 get { } //Length: 24
	}

	private static GillaStrands() { }

	public GillaStrands() { }

	[CompilerGenerated]
	internal static long <Places>g__Key|59_0(int v0, int v1) { }

	private int Anchor(Transform t) { }

	private void Begin(Transform sideA, Transform sideB, Vector3 where, Vector3 outWay, Vector3 along, float across, float longWay, int many, float scale) { }

	public static GillaStrands Between(Transform a, Transform b, Vector3 at, Vector3 outWay, Vector3 along, float across, float longWay, int many, float size) { }

	private void Build() { }

	private static bool CapOf(Transform piece, Vector3 cut, float near, List<Spot> found, int many, out Vector3 middle, out float round, out Vector3 into) { }

	private void Draw() { }

	private void Drip(Vector3 at, Vector3 going, float big) { }

	public void EndsOf(int i, out Vector3 onA, out Vector3 onB, out int kind, out bool whole) { }

	private void Falling(float dt) { }

	private void Fetch() { }

	public int get_Many() { }

	private void Hang(Strand st, Vector3 A, Vector3 B, float far, float dt) { }

	private void HoldBack(Vector3 toA, float share, float dt) { }

	private static void InsideOf(Transform half, List<Spot> found, List<Vector3> rim) { }

	private void LateUpdate() { }

	private static Vector3 MiddleOf(List<int> tris, out float round) { }

	private Spot Nearest(List<Spot> on, Vector3 to, Kind kind) { }

	private void OnDestroy() { }

	private End OnSkin(Transform[] bones, BoneWeight by, Vector3 at, Transform steady) { }

	private Spot Pick(List<Spot> on, Kind kind, List<Vector3> rim) { }

	private static void Places(List<int> tris, Vector3 into, Transform on, int many, List<Spot> found) { }

	private End Rigid(Transform t, Vector3 world) { }

	private static Vector2[] Round(int sides) { }

	private static void Rounded(Strand st) { }

	private void Shape(Strand st, Vector3 p, Vector3 q, Vector3 flat) { }

	private void Snap(Strand st, float dt) { }

	private static Transform Steady(Transform side) { }

	public void Step(float dt) { }

	private static void TorsoCap(SkinnedMeshRenderer torso, Transform[] bones, BoneWeight[] weights, Vector3 near, float reach, Vector3 into, int many, List<Spot> found) { }

	private static SkinnedMeshRenderer TorsoOf(Transform side) { }

	private static float ToSegment(Vector3 p, Vector3 from, Vector3 to) { }

	private float Want(Kind kind) { }

	private static BoneWeight[] WeightsOf(Mesh m) { }

	private Vector3 Where(in End e) { }

}

