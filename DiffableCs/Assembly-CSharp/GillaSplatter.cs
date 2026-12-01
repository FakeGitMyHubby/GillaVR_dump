//Type is in global namespace

public class GillaSplatter : MonoBehaviour
{
	private struct <>c__DisplayClass35_0
	{
		public GillaSplashGame game; //Field offset: 0x0

	}

	private enum Kind : byte
	{
		Splash = null,
		Drop = null,
		Pool = null,
	}

	private static GillaSplatter here; //Field offset: 0x0
	private static GillaGoreAssets gore; //Field offset: 0x8
	public static bool OnBodies; //Field offset: 0x10
	private static float rayed; //Field offset: 0x14
	private static float rayedAt; //Field offset: 0x18
	private Mesh mesh; //Field offset: 0x20
	private Vector3[] verts; //Field offset: 0x28
	private Vector3[] normals; //Field offset: 0x30
	private Vector2[] uvs; //Field offset: 0x38
	private Color32[] colours; //Field offset: 0x40
	private readonly float[] born; //Field offset: 0x48
	private readonly byte[] lit; //Field offset: 0x50
	private readonly Collider[] onCol; //Field offset: 0x58
	private readonly bool[] rides; //Field offset: 0x60
	private readonly Vector3[] onLocal; //Field offset: 0x68
	private readonly Vector3[] onFaces; //Field offset: 0x70
	private readonly Vector3[] onAt; //Field offset: 0x78
	private readonly Quaternion[] onTurn; //Field offset: 0x80
	private readonly Kind[] kinds; //Field offset: 0x88
	private readonly float[] lasts; //Field offset: 0x90
	private readonly float[] sizes; //Field offset: 0x98
	private readonly int[] merged; //Field offset: 0xA0
	private readonly int[] serials; //Field offset: 0xA8
	private readonly Object[] keptBy; //Field offset: 0xB0
	private readonly List<ValueTuple<float, Vector3, Vector3, Collider, float>> falling; //Field offset: 0xB8
	private int showing; //Field offset: 0xC0
	private float nextFade; //Field offset: 0xC4
	private readonly Vector3[] dirs; //Field offset: 0xC8
	private readonly Color[] heard; //Field offset: 0xD0

	private static GillaGoreAssets Gore
	{
		 get { } //Length: 316
	}

	private static GillaSplatter() { }

	public GillaSplatter() { }

	public static void Around(Vector3 at, float strength, Dismemberment not = null) { }

	private void Awake() { }

	private static void Bodies(Vector3 at, float strength, Dismemberment not) { }

	private static bool Body(Dismemberment copy, Vector3 at, float reach, float strength, Dismemberment not) { }

	public static void CarryOver(Renderer from, Renderer to) { }

	public static void Drip(Vector3 from, float size) { }

	private void Drop(int i) { }

	private static bool Fits(Vector3 at, Vector3 normal, Vector3 side, Vector3 up, float size) { }

	private bool Follow(bool all) { }

	private static void FreshRays() { }

	private static GillaGoreAssets get_Gore() { }

	private void Ground(Vector3 at, float strength) { }

	internal static void Here() { }

	private static bool InWater(Vector3 at) { }

	private bool Kept(int i) { }

	private void Land() { }

	public static Vector4 Landed(Transform body, Vector3 at, float radius) { }

	private static bool Moves(Collider col) { }

	private void OnDestroy() { }

	public static int Pool(Vector3 at, Vector3 normal, Collider on, float size, float most, Object keptBy, out float room) { }

	private void Push() { }

	private static int RaysNow(int want) { }

	public static bool Resize(int handle, float size) { }

	private void Size(int i, float size) { }

	private int Splat(Vector3 at, Vector3 normal, float size, Vector3 came, Collider on, int tile, float stays, Kind kind, bool fit) { }

	public static void Stain(Dismemberment copy, Vector3 worldPoint, float radius, Stuff stuff) { }

	public static void Stain(int playerId, Vector3 worldPoint, float radius, Stuff stuff) { }

	public static void Stump(Dismemberment copy, Vector3 at, float radius) { }

	private int Take() { }

	public static void ThrowAgain(Dismemberment copy, Vector4 v) { }

	public static Vector4 Thrown(Transform body, Vector3 from, float strength) { }

	private void Tile(int i, int tile) { }

	private void Update() { }

}

