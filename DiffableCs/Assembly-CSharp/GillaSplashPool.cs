//Type is in global namespace

public class GillaSplashPool : MonoBehaviour
{
	private sealed class <>c__DisplayClass67_0
	{
		public GillaSplashGame game; //Field offset: 0x10

		public <>c__DisplayClass67_0() { }

		internal bool <Winners>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	public static readonly List<GillaSplashPool> All; //Field offset: 0x0
	private static readonly int[] StepC; //Field offset: 0x8
	private static readonly int[] StepR; //Field offset: 0x10
	private static readonly int FoamTexId; //Field offset: 0x18
	private static readonly int FoamRectId; //Field offset: 0x1C
	public int index; //Field offset: 0x20
	public Rect area; //Field offset: 0x24
	public float depth; //Field offset: 0x34
	public Transform monsterStart; //Field offset: 0x38
	public float cell; //Field offset: 0x40
	public int cols; //Field offset: 0x44
	public int rows; //Field offset: 0x48
	private byte[] cells; //Field offset: 0x50
	public Renderer surface; //Field offset: 0x58
	public Footprint[] standing; //Field offset: 0x60
	public Color murk; //Field offset: 0x68
	private readonly List<Footprint> feet; //Field offset: 0x78
	private Texture2D foamMap; //Field offset: 0x80
	private byte[] foamBytes; //Field offset: 0x88

	private byte[] Cells
	{
		 get { } //Length: 8
	}

	public Texture2D FoamMap
	{
		 get { } //Length: 8
	}

	public Vector4 FoamRect
	{
		 get { } //Length: 152
	}

	public float Surface
	{
		 get { } //Length: 40
	}

	private static GillaSplashPool() { }

	public GillaSplashPool() { }

	public static GillaSplashPool At(Vector3 world) { }

	private Vector2 CellMiddle(int c, int r) { }

	private ValueTuple<int, int> CellOf(Vector2 local) { }

	private bool Clear(Vector2 a, Vector2 b) { }

	public void DrawFoam() { }

	private bool Free(int c, int r) { }

	public Vector3 FreeNear(Vector3 world) { }

	private byte[] get_Cells() { }

	public Texture2D get_FoamMap() { }

	public Vector4 get_FoamRect() { }

	public float get_Surface() { }

	public bool In(Vector3 world, float margin = null) { }

	public void Lay(List<Footprint> platforms) { }

	public Vector2 Local(Vector3 world) { }

	public static GillaSplashPool Near(Vector3 world, float round) { }

	private bool NearestFree(Vector2 local, out ValueTuple<int, int> at) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public bool Over(Vector3 world) { }

	public List<Vector3> Path(Vector3 from, Vector3 to) { }

	public Vector3 RandomSpot(Vector3 from, float awayFrom) { }

	public static void Ripple(Vector3 at, float strength) { }

	private void Stamp(in Footprint f, int w, int h, float scale) { }

	public Vector3 World(Vector2 local) { }

}

