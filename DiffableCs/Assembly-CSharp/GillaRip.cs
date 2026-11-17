//Type is in global namespace

public static class GillaRip
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_1
	{
		public int e; //Field offset: 0x10
		public <>c__DisplayClass10_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass10_1() { }

		internal void <.ctor>b__1(int sq) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0`1
	{
		public Func<T> work; //Field offset: 0x0

		public <>c__DisplayClass23_0`1() { }

		internal T <Next>b__0(Task _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public Source source; //Field offset: 0x10
		public int side; //Field offset: 0x18
		public int tear; //Field offset: 0x1C

		public <>c__DisplayClass25_0() { }

		internal Half <PrepareMesh>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public Mesh m; //Field offset: 0x10
		public Vector3[] at; //Field offset: 0x18
		public Vector3[] faces; //Field offset: 0x20
		public int[] corners; //Field offset: 0x28
		public Bounds bounds; //Field offset: 0x30

		public <>c__DisplayClass31_0() { }

		internal BoneShape <PrepareShape>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public int sign; //Field offset: 0x10
		public int seed; //Field offset: 0x14
		public Along along; //Field offset: 0x18
		public Source read; //Field offset: 0x40

		public <>c__DisplayClass39_0() { }

		internal Half <Cut>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public int seed; //Field offset: 0x10
		public Along along; //Field offset: 0x14

		public <>c__DisplayClass40_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_1
	{
		public Source r; //Field offset: 0x10
		public int side; //Field offset: 0x18
		public <>c__DisplayClass40_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass40_1() { }

		internal Half <Begin>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public float gone; //Field offset: 0x10
		public int sign; //Field offset: 0x14
		public int seed; //Field offset: 0x18

		public <>c__DisplayClass44_0() { }

		internal bool <Work>b__0(Vector3 a, Vector3 b) { }

		internal float <Work>g__Over|1(Vector3 p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public Stopwatch clock; //Field offset: 0x10
		public Half half; //Field offset: 0x18
		public float lapFrom; //Field offset: 0x20
		public Shape s; //Field offset: 0x28
		public float fine; //Field offset: 0x30

		public <>c__DisplayClass47_0() { }

		internal int <Bowl>b__1(List<int> a, List<int> b) { }

		internal bool <Bowl>b__2(Vector3 a, Vector3 b) { }

		internal float <Bowl>g__Lap|0(int i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		public Shape s; //Field offset: 0x10
		public Dictionary<Vector3Int, List<int>> cells; //Field offset: 0x18
		public Dictionary<int, List<int>> onward; //Field offset: 0x20

		public <>c__DisplayClass52_0() { }

		internal int <Loops>b__2(int x, int y) { }

		internal int <Loops>g__Point|0(int v) { }

		internal void <Loops>g__TakeEdge|1(int a, int b) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass56_0
	{
		public Shape c; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public BoneShape s; //Field offset: 0x10
		public float gone; //Field offset: 0x18
		public float thick; //Field offset: 0x1C
		public int sign; //Field offset: 0x20
		public int seed; //Field offset: 0x24
		public Vector4[] holes; //Field offset: 0x28
		public Vector4[] axes; //Field offset: 0x30
		public Vector4[] sides; //Field offset: 0x38
		public int holeCount; //Field offset: 0x40
		public Vector3 faceAt; //Field offset: 0x44
		public float faceAcross; //Field offset: 0x50
		public Along along; //Field offset: 0x54

		public <>c__DisplayClass58_0() { }

		internal object <Bones>b__0() { }

	}

	public struct Along
	{
		public Vector3 n; //Field offset: 0x0
		public Vector3 y; //Field offset: 0xC
		public Vector3 z; //Field offset: 0x18
		public float off; //Field offset: 0x24

		public bool IsMiddle
		{
			 get { } //Length: 156
		}

		public string Key
		{
			 get { } //Length: 552
		}

		public static Along Middle
		{
			 get { } //Length: 212
		}

		public static Along Across(Vector3 normal, float off) { }

		public bool get_IsMiddle() { }

		public string get_Key() { }

		public static Along get_Middle() { }

		public Vector3 In(Vector3 p) { }

		public Vector3 Out(Vector3 q) { }

		public Vector3 Way(Vector3 d) { }

		public Vector3 WayIn(Vector3 d) { }

	}

	internal class Built
	{
		public string name; //Field offset: 0x10
		public List<Vector3> at; //Field offset: 0x18
		public List<Vector3> normals; //Field offset: 0x20
		public List<Vector3> third; //Field offset: 0x28
		public List<Vector3> fourth; //Field offset: 0x30
		public List<Vector2> uv; //Field offset: 0x38
		public List<Vector4> second; //Field offset: 0x40
		public List<Vector2> secondShort; //Field offset: 0x48
		public BoneWeight[] weights; //Field offset: 0x50
		public Matrix4x4[] binds; //Field offset: 0x58
		public List<int>[] tris; //Field offset: 0x60
		public bool workOutNormals; //Field offset: 0x68
		public float flipNormals; //Field offset: 0x6C
		public List<Vector2> thirdShort; //Field offset: 0x70

		public Built() { }

	}

	public class Half
	{
		internal Built builtSkin; //Field offset: 0x10
		internal Built builtInside; //Field offset: 0x18
		private Mesh skin_; //Field offset: 0x20
		private Mesh inside_; //Field offset: 0x28
		public Vector3 middle; //Field offset: 0x30
		public float across; //Field offset: 0x3C
		public float took; //Field offset: 0x40
		public int loops; //Field offset: 0x44
		public int covered; //Field offset: 0x48
		public int open; //Field offset: 0x4C
		public readonly float[] laps; //Field offset: 0x50
		public int rimEdges; //Field offset: 0x58
		public int fleshPoints; //Field offset: 0x5C

		public Mesh inside
		{
			 get { } //Length: 192
		}

		public Mesh skin
		{
			 get { } //Length: 188
		}

		public Half() { }

		public Mesh get_inside() { }

		public Mesh get_skin() { }

	}

	private sealed class RimGrid
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public RimGrid <>4__this; //Field offset: 0x10
			public int[] count; //Field offset: 0x18
			public int[] fill; //Field offset: 0x20
			public Action<int> <>9__0; //Field offset: 0x28

			public <>c__DisplayClass10_0() { }

			internal void <.ctor>b__0(int sq) { }

		}

		[CompilerGenerated]
		private struct <>c__DisplayClass7_0
		{
			public Dictionary<long, int> on; //Field offset: 0x0
			public Func<Vector3, float> into; //Field offset: 0x8
			public Shape <>4__this; //Field offset: 0x10

		}

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"a", "b"})]
		private readonly List<ValueTuple<Vector2, Vector2>> edges; //Field offset: 0x10
		private readonly float size; //Field offset: 0x18
		private readonly float x0; //Field offset: 0x1C
		private readonly float y0; //Field offset: 0x20
		private readonly int across; //Field offset: 0x24
		private readonly int down; //Field offset: 0x28
		private readonly int[] start; //Field offset: 0x30
		private readonly int[] inSquare; //Field offset: 0x38
		private readonly int[] seen; //Field offset: 0x40
		private int look; //Field offset: 0x48

		public RimGrid(List<ValueTuple<Vector2, Vector2>> edges, float size) { }

		private int Col(float x) { }

		public float Nearest(Vector2 p) { }

		private int Row(float y) { }

		private void Span(int e, Action<int> each) { }

	}

	private class Shape
	{
		[CompilerGenerated]
		private struct <>c__DisplayClass6_0
		{
			public Func<Vector3, Vector3, bool> splits; //Field offset: 0x0
			public Shape <>4__this; //Field offset: 0x8

		}

		[CompilerGenerated]
		private struct <>c__DisplayClass6_1
		{
			public Dictionary<long, int> mids; //Field offset: 0x0

		}

		[CompilerGenerated]
		private struct <>c__DisplayClass6_2
		{
			public List<int> now; //Field offset: 0x0

		}

		[CompilerGenerated]
		private struct <>c__DisplayClass71_0
		{
			public bool[] inside; //Field offset: 0x0

		}

		public readonly List<Vector3> at; //Field offset: 0x10
		public readonly List<Vector3> faces; //Field offset: 0x18
		public readonly List<Vector2> uv; //Field offset: 0x20
		public readonly List<BoneWeight> weights; //Field offset: 0x28
		public List<int>[] tris; //Field offset: 0x30

		public Shape() { }

		[CompilerGenerated]
		private int <Clip>g__Cross|7_0(int keep, int gone, ref <>c__DisplayClass7_0 unnamed_param_2) { }

		[CompilerGenerated]
		internal static void <Refine>g__Add|6_1(int a, int b, int c, ref <>c__DisplayClass6_2 unnamed_param_3) { }

		[CompilerGenerated]
		private int <Refine>g__Mid|6_0(int a, int b, ref <>c__DisplayClass6_0 unnamed_param_2, ref <>c__DisplayClass6_1 unnamed_param_3) { }

		public int Between(int a, int b, float t) { }

		public List<ValueTuple<int, int>> Clip(Func<Vector3, float> into) { }

		public void Refine(Func<Vector3, Vector3, bool> splits, int passes) { }

	}

	private class Source
	{
		public string name; //Field offset: 0x10
		public Vector3[] at; //Field offset: 0x18
		public Vector3[] faces; //Field offset: 0x20
		public Vector2[] uv; //Field offset: 0x28
		public BoneWeight[] weights; //Field offset: 0x30
		public Matrix4x4[] binds; //Field offset: 0x38
		public int[][] tris; //Field offset: 0x40

		public Source() { }

	}

	public const int Seeds = null; //Field offset: 0x0
	public static readonly ConcurrentQueue<string> OwnCutTimes; //Field offset: 0x0
	private const float PastFlesh = null; //Field offset: 0x0
	private const float MostOff = null; //Field offset: 0x0
	private const float FineInsideSaw = null; //Field offset: 0x0
	public const float Deep = null; //Field offset: 0x0
	private const float FineSkin = null; //Field offset: 0x0
	private const float Band = null; //Field offset: 0x0
	public const float SawTear = null; //Field offset: 0x0
	public const int SawSeed = null; //Field offset: 0x0
	private const float FineInside = null; //Field offset: 0x0
	private static readonly Dictionary<ValueTuple<string, int, int>, Task<Half>> cuts; //Field offset: 0x8
	private static Task queue; //Field offset: 0x10
	private static readonly ProfilerMarker CutMark; //Field offset: 0x18
	private static readonly ProfilerMarker MeshMark; //Field offset: 0x20
	private static int made; //Field offset: 0x28
	public static int RimGridMisses; //Field offset: 0x2C

	public static bool Ready
	{
		 get { } //Length: 100
	}

	private static GillaRip() { }

	[CompilerGenerated]
	internal static int <Bone>g__Put|60_0(Vector3 at, Vector3 face, float isBreak, float byBreak, ref <>c__DisplayClass60_0 unnamed_param_4) { }

	[CompilerGenerated]
	internal static Vector2Int <Bowl>g__SquareOf|47_3(Vector2 p) { }

	[CompilerGenerated]
	internal static float <EarClip>g__Turn|55_0(Vector2 a, Vector2 b, Vector2 d) { }

	[CompilerGenerated]
	internal static float <Flip>g__Across|56_0(int a, int b, int d, ref <>c__DisplayClass56_0 unnamed_param_3) { }

	[CompilerGenerated]
	internal static float <Flip>g__Turn|56_1(Vector2 a, Vector2 b, Vector2 d) { }

	private static int AddBone(Span<int> bone, Span<float> much, int n, int which, float how) { }

	private static float Area(Shape s, List<int> loop) { }

	private static void Back(Half half, Along along) { }

	public static void Begin(Mesh source, int seed, Along along, CancellationToken drop = null) { }

	private static Built Bone(BoneShape s, float gone, float thick, int sign, int seed, Vector4[] holes, Vector4[] axes, Vector4[] sides, int holeCount, Vector3 faceAt, float faceAcross, Along along) { }

	public static Mesh BoneMesh(object made) { }

	public static Task<object> Bones(Mesh whole, float gone, float thick, int sign, int seed, Vector4[] holes, Vector4[] axes, Vector4[] sides, int holeCount, Vector3 faceAt, float faceAcross) { }

	public static Task<object> Bones(Mesh whole, float gone, float thick, int sign, int seed, Vector4[] holes, Vector4[] axes, Vector4[] sides, int holeCount, Vector3 faceAt, float faceAcross, Along along) { }

	private static void Bowl(Shape s, List<ValueTuple<int, int>> rim, Source source, Half half, int sign, int seed, float handed, Stopwatch clock = null) { }

	public static Half Cut(Mesh source, int sign, int seed) { }

	public static Half Cut(Mesh source, int sign, int seed, Along along) { }

	public static bool DrawsFlesh(Material[] mats) { }

	private static void EarClip(Shape c, int start, int count) { }

	public static void FleshChannels(Mesh m) { }

	private static void Flip(Shape c) { }

	public static void Forget(Mesh source, int seed, Along along) { }

	public static bool get_Ready() { }

	private static bool Inside(Shape s, List<int> loop, Vector2 p) { }

	public static float Into(Vector3 p, int sign, int seed) { }

	public static bool IsReady(Mesh source, int seed, Along along) { }

	public static float Line(float y, float z, int seed) { }

	private static List<List<int>> Loops(Shape s, List<ValueTuple<int, int>> rim, Half half) { }

	private static Mesh Make(Built b) { }

	public static void MakeOneMore() { }

	private static BoneWeight Mix(BoneWeight a, BoneWeight b, float t) { }

	internal static BoneWeight MixWeights(BoneWeight a, BoneWeight b, float t) { }

	private static Task<T> Next(Func<T> work) { }

	public static int PickSeed() { }

	public static void Prepare(Dismemberment body) { }

	private static void PrepareMesh(Mesh mesh) { }

	private static void PrepareShape(Mesh m) { }

	private static Source Read(Mesh m) { }

	private static Built Skin(Shape s, Source source, Func<Vector3, float> over, float tearScale) { }

	private static float ToSegment(Vector2 p, Vector2 a, Vector2 b) { }

	public static Mesh Trim(Mesh whole, int sign, int seed) { }

	public static Mesh Trim(Mesh whole, int sign, int seed, Along along) { }

	private static Half Work(Source source, int sign, int seed) { }

	private static Half Work(Source source, int sign, int seed, Along along) { }

	private static Vector2 YZ(Vector3 p) { }

}

