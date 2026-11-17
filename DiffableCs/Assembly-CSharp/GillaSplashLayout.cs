//Type is in global namespace

public static class GillaSplashLayout
{
	[CompilerGenerated]
	private struct <>c__DisplayClass17_0
	{
		public Random rng; //Field offset: 0x0
		public string[] picks; //Field offset: 0x8
		public float safeShare; //Field offset: 0x10
		public float lo; //Field offset: 0x14
		public float hi; //Field offset: 0x18
		public Rect w; //Field offset: 0x1C
		public Hall hall; //Field offset: 0x30

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass99_0
	{
		public int map; //Field offset: 0x10
		public GillaSplashGame <>4__this; //Field offset: 0x18

		public <>c__DisplayClass99_0() { }

		internal bool <VotesFor>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	public struct Hall
	{
		public Rect water; //Field offset: 0x0
		public Vector3[] pillars; //Field offset: 0x10

	}

	public struct Kind
	{
		public string name; //Field offset: 0x0
		public string model; //Field offset: 0x8
		public float across; //Field offset: 0x10
		public float along; //Field offset: 0x14
		public bool safe; //Field offset: 0x18

		public Kind(string name, string model, float across, float along, bool safe = null) { }

	}

	public struct Spot
	{
		public int kind; //Field offset: 0x0
		public float x; //Field offset: 0x4
		public float z; //Field offset: 0x8
		public float yaw; //Field offset: 0xC

	}

	public static readonly Kind[] Kinds; //Field offset: 0x0
	public const int Styles = null; //Field offset: 0x0
	public const int MostInAHall = null; //Field offset: 0x0
	private const float Grid = null; //Field offset: 0x0
	private const float YawStep = null; //Field offset: 0x0
	private static readonly string[][][] Picks; //Field offset: 0x8

	private static GillaSplashLayout() { }

	[CompilerGenerated]
	internal static Vector2 <LayHall>g__Middle|17_2(int i, ref <>c__DisplayClass17_1 unnamed_param_1) { }

	[CompilerGenerated]
	internal static bool <LayHall>g__Place|17_1(Vector2[] from, Vector2 at, float heading, ref <>c__DisplayClass17_0 unnamed_param_3, ref <>c__DisplayClass17_1 unnamed_param_4) { }

	[CompilerGenerated]
	internal static float <LayHall>g__R|17_0(float a, float b, ref <>c__DisplayClass17_0 unnamed_param_2) { }

	public static float Apart(Vector2[] p, Vector2[] q) { }

	public static Vector2[] Corners(float x, float z, float across, float along, float yaw) { }

	public static ValueTuple<float, float> Gaps(int style, int round) { }

	public static float Hard(int round) { }

	public static int HowMany(int round) { }

	private static int KindOf(string name) { }

	private static List<Spot> LayHall(Hall hall, string[] picks, int style, int round, Random rng) { }

	public static List<Spot> Make(Hall[] halls, int style, int round, Random rng) { }

	public static List<Spot> MakeHall(Hall hall, int style, int round, Random rng) { }

	private static float Nearest(Vector2[] points, Vector2[] edges) { }

	public static int Pack(in Spot s) { }

	private static float PointApart(Vector2 point, Vector2 middle, float across, float along, float yaw) { }

	private static int SafeLike(int kind) { }

	public static float SafeShare(int round) { }

	private static bool Separated(Vector2[] a, Vector2[] b) { }

	public static Spot Unpack(int v) { }

}

