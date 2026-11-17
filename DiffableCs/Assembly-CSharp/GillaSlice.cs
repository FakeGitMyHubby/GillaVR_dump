//Type is in global namespace

public static class GillaSlice
{
	private class Points
	{
		public int count; //Field offset: 0x10
		public int[] bone; //Field offset: 0x18
		public float[] weight; //Field offset: 0x20
		public Vector3[] at; //Field offset: 0x28
		public Vector3[] way; //Field offset: 0x30
		public Vector3[][] shape; //Field offset: 0x38

		public Points() { }

	}

	private class Side
	{
		public readonly List<Vector3> at; //Field offset: 0x10
		public readonly List<Vector3> normals; //Field offset: 0x18
		public readonly List<Vector4> tangents; //Field offset: 0x20
		public readonly List<Color> colors; //Field offset: 0x28
		public readonly List<Vector4>[] uvs; //Field offset: 0x30
		public List<int>[] tris; //Field offset: 0x38
		public readonly Dictionary<int, int> from; //Field offset: 0x40
		public readonly Dictionary<long, int> onEdge; //Field offset: 0x48

		public int Count
		{
			 get { } //Length: 144
		}

		public Side() { }

		public int get_Count() { }

	}

	private class Source
	{
		public string name; //Field offset: 0x10
		public Vector3[] at; //Field offset: 0x18
		public Vector3[] normals; //Field offset: 0x20
		public Vector4[] tangents; //Field offset: 0x28
		public Color[] colors; //Field offset: 0x30
		public readonly List<Vector4>[] uvs; //Field offset: 0x38
		public int[][] tris; //Field offset: 0x40
		public Material[] materials; //Field offset: 0x48
		public bool shadows; //Field offset: 0x50
		public bool cut; //Field offset: 0x51
		public bool plus; //Field offset: 0x52
		public Bounds bounds; //Field offset: 0x54

		public Source() { }

	}

	public const int MostDepth = null; //Field offset: 0x0
	private const float LipSoak = null; //Field offset: 0x0
	private const float MostAcross = null; //Field offset: 0x0
	private const float MostJoin = null; //Field offset: 0x0
	private const int MostSweeps = null; //Field offset: 0x0
	private const int Samples = null; //Field offset: 0x0
	private const float EachSide = null; //Field offset: 0x0
	private const float SweepStep = null; //Field offset: 0x0
	public static string LastRefused; //Field offset: 0x0
	private const int LeastTriangles = null; //Field offset: 0x0
	public const float Settle = null; //Field offset: 0x0
	public const float Reach = null; //Field offset: 0x0
	public const float LeastSize = null; //Field offset: 0x0
	public const int MostPieces = null; //Field offset: 0x0
	private static readonly string[] Frames; //Field offset: 0x8
	[CompilerGenerated]
	private static int <Made>k__BackingField; //Field offset: 0x10
	public static float LastOpen; //Field offset: 0x14
	public static float WorstOpen; //Field offset: 0x18
	private static int countedAt; //Field offset: 0x1C
	private static int counted; //Field offset: 0x20

	public static int Made
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static int SlicesOut
	{
		 get { } //Length: 680
	}

	private static GillaSlice() { }

	[CompilerGenerated]
	internal static long <Cap>g__Edge|52_3(int a, int b) { }

	[CompilerGenerated]
	internal static Vector3 <Cap>g__First|52_5(List<int> c, ref <>c__DisplayClass52_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static Vector2 <Cap>g__Flat|52_2(int i, ref <>c__DisplayClass52_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static Vector3 <Cap>g__Last|52_6(List<int> c, ref <>c__DisplayClass52_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static void <Cap>g__Link|52_1(int a, int b, ref <>c__DisplayClass52_0 unnamed_param_2) { }

	[CompilerGenerated]
	internal static int <Cap>g__Mid|52_7(int a, int b, ref <>c__DisplayClass52_0 unnamed_param_2) { }

	[CompilerGenerated]
	internal static int <Cap>g__PointOf|52_0(Vector3 v, ref <>c__DisplayClass52_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static void <Cap>g__Walk|52_4(int start, ref <>c__DisplayClass52_0 unnamed_param_1) { }

	private static bool Across(GillaPieceId piece, Vector3 point, Vector3 normal, out float through) { }

	public static bool Apply(PieceKey key, byte frame, Vector3 localPoint, Vector3 localNormal, Vector3 near, float most) { }

	private static float Area(Vector2[] poly) { }

	private static Transform Bone(GillaPieceId piece, string name) { }

	private static GameObject Build(GillaPieceId was, PieceKey key, Transform root, List<ValueTuple<Source, Side>> parts, List<int> capTris, List<Vector3> capAt, List<float> capLip, Vector3 faces, Vector3 nL, GillaGoreAssets gore, TornPiece source, GillaCorpse body, float mass, Vector3 going, Vector3 spin) { }

	private static List<int> Cap(List<ValueTuple<Vector3, Vector3>> segments, Vector3 p, Vector3 n, out List<Vector3> at, out List<float> lip) { }

	private static bool Cut(GillaPieceId piece, Vector3 point, Vector3 normal) { }

	private static List<int> EarClip(Vector2[] poly) { }

	public static GillaPieceId Find(PieceKey key) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	private static Transform FrameOf(GillaPieceId piece, Vector3 point, out byte frame) { }

	private static void Free(GillaPieceId p, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin) { }

	[CompilerGenerated]
	public static int get_Made() { }

	public static int get_SlicesOut() { }

	public static void GoneWith(GillaCorpse body) { }

	public static GillaPieceId HeldIn(int by, bool right) { }

	public static void HoldIt(PlayerRef by, bool right, PieceKey key, Vector3 pos, Quaternion rot) { }

	private static bool InTriangle(Vector2 q, Vector2 a, Vector2 b, Vector2 c) { }

	public static void LetGo(PlayerRef by, bool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin) { }

	private static Vector3 Middle(GillaPieceId piece) { }

	public static void Name(GameObject piece, PieceKey key, GillaCorpse body = null) { }

	public static GillaPieceId NearestFree(Vector3 at, float reach, out float away) { }

	private static Side NewSide(Source s) { }

	private static int OnEdge(Side side, Source s, int i, int j, float t) { }

	private static List<Source> Read(GillaPieceId piece, Transform root, Vector3 point, List<Mesh> made) { }

	public static bool Ready(GillaPieceId p) { }

	[CompilerGenerated]
	private static void set_Made(int value) { }

	public static bool Slice(GillaPieceId piece, Vector3 point, Vector3 normal, out byte frame, out Vector3 localPoint, out Vector3 localNormal) { }

	private static bool Sliceable(GillaPieceId p) { }

	private static ValueTuple<Side, Side> Split(Source s, Vector3 p, Vector3 n, List<ValueTuple<Vector3, Vector3>> segments) { }

	private static int Take(Side side, Source s, int i) { }

	public static void Touching(Vector3 back, Vector3 tip, float reach, List<ValueTuple<GillaPieceId, Vector3>> found, bool all = null, Nullable<Vector3> back0 = null, Nullable<Vector3> tip0 = null) { }

	private static Side Whole(Source s) { }

	private static float WholeVolume(List<ValueTuple<Source, Side>> parts, Bounds side) { }

	private static bool Within(Vector2 q, Vector2[] poly) { }

}

