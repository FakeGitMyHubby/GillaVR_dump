//Type is in global namespace

public static class GillaShatter
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<List<int>> <>9__54_5; //Field offset: 0x8
		public static Comparison<ValueTuple<int, List<int>>> <>9__54_12; //Field offset: 0x10
		public static Comparison<ValueTuple<GameObject, BoxCollider, TornPiece, float, Bounds>> <>9__56_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int <Make>b__56_0(ValueTuple<GameObject, BoxCollider, TornPiece, float, Bounds> x, ValueTuple<GameObject, BoxCollider, TornPiece, float, Bounds> y) { }

		internal int <Split>b__54_12(ValueTuple<int, List<int>> x, ValueTuple<int, List<int>> y) { }

		internal int <Split>b__54_5(List<int> x, List<int> y) { }

	}

	private sealed class <>c__DisplayClass30_0
	{
		public Job job; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal List<Chunk> <Part>b__0() { }

	}

	private struct <>c__DisplayClass54_0
	{
		public int[] weld; //Field offset: 0x0
		public Vector3[] P; //Field offset: 0x8
		public Vector3[] faces; //Field offset: 0x10
		public bool[] slabDone; //Field offset: 0x18
		public Vector3[] slabs; //Field offset: 0x20
		public bool[] backDone; //Field offset: 0x28
		public Vector3[] backs; //Field offset: 0x30
		public Vector3 mean; //Field offset: 0x38
		public Vector3 axis; //Field offset: 0x44
		public float lo; //Field offset: 0x50
		public float keep; //Field offset: 0x54
		public float hi; //Field offset: 0x58
		public float inward; //Field offset: 0x5C
		public int n; //Field offset: 0x60
		public Random rng; //Field offset: 0x68
		public int[] parent; //Field offset: 0x70
		public Dictionary<long, int> byEdge; //Field offset: 0x78
		public int[] of; //Field offset: 0x80
		public Dictionary<int, int> outer; //Field offset: 0x88
		public List<Vector3> verts; //Field offset: 0x90
		public List<Vector3> norms; //Field offset: 0x98
		public Vector3[] N; //Field offset: 0xA0
		public List<Vector2> uvs; //Field offset: 0xA8
		public Vector2[] uv0; //Field offset: 0xB0
		public Dictionary<int, int> inner; //Field offset: 0xB8
		public Dictionary<long, int> used; //Field offset: 0xC0
		public List<int> meat; //Field offset: 0xC8
		public List<ValueTuple<int, List<int>>> bySub; //Field offset: 0xD0
		public Scratch s; //Field offset: 0xD8

	}

	private struct <>c__DisplayClass54_1
	{
		public bool thin; //Field offset: 0x0

	}

	private struct <>c__DisplayClass54_2
	{
		public Vector3 normal; //Field offset: 0x0
		public Vector3 along; //Field offset: 0xC
		public Vector3 down; //Field offset: 0x18

	}

	private sealed class <>c__DisplayClass74_0
	{
		public GillaServerPanel <>4__this; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18

		public <>c__DisplayClass74_0() { }

		internal bool <LateUpdate>b__0(NetworkApe ape) { }

	}

	private sealed class Chunk
	{
		public Vector3 centre; //Field offset: 0x10
		public Vector3 velocity; //Field offset: 0x1C
		public Vector3 spin; //Field offset: 0x28
		public Vector3 low; //Field offset: 0x34
		public Vector3 high; //Field offset: 0x40
		public Vector3[] verts; //Field offset: 0x50
		public Vector3[] norms; //Field offset: 0x58
		public Vector2[] uvs; //Field offset: 0x60
		public List<ValueTuple<int, int[]>> subs; //Field offset: 0x68
		public int[] meat; //Field offset: 0x70
		public float size; //Field offset: 0x78
		public float life; //Field offset: 0x7C

		public Chunk() { }

	}

	private sealed class Job
	{
		public Vector3[] P; //Field offset: 0x10
		public Vector3[] N; //Field offset: 0x18
		public Vector2[] uv; //Field offset: 0x20
		public List<ValueTuple<int, int, int, int>> all; //Field offset: 0x28
		public Vector3 from; //Field offset: 0x30
		public Vector3 push; //Field offset: 0x3C
		public Vector3 patchAt; //Field offset: 0x48
		public float patchRadius; //Field offset: 0x54
		public float inward; //Field offset: 0x58
		public int many; //Field offset: 0x5C
		public int seed; //Field offset: 0x60
		public string name; //Field offset: 0x68
		public Material[] outside; //Field offset: 0x70
		public Material flesh; //Field offset: 0x78
		public AudioClip[] thuds; //Field offset: 0x80
		public List<Collider> notWith; //Field offset: 0x88
		public Task<List<Chunk>> made; //Field offset: 0x90
		public GillaShardSet set; //Field offset: 0x98
		public Material[] mine; //Field offset: 0xA0

		public Job() { }

	}

	private sealed class Scratch
	{
		public int[] weld; //Field offset: 0x10
		public int[] of; //Field offset: 0x18
		public int[] parent; //Field offset: 0x20
		public Vector3[] faces; //Field offset: 0x28
		public Vector3[] backs; //Field offset: 0x30
		public Vector3[] slabs; //Field offset: 0x38
		public bool[] backDone; //Field offset: 0x40
		public bool[] slabDone; //Field offset: 0x48
		public float[] near; //Field offset: 0x50
		public readonly Dictionary<Vector3Int, int> keys; //Field offset: 0x58
		public readonly List<ValueTuple<int, int, int, int>> tris; //Field offset: 0x60
		public readonly List<Vector3> mids; //Field offset: 0x68
		public readonly List<Vector3> seeds; //Field offset: 0x70
		public readonly Dictionary<long, int> byEdge; //Field offset: 0x78
		public readonly Dictionary<long, int> used; //Field offset: 0x80
		public readonly Dictionary<int, List<int>> groups; //Field offset: 0x88
		public readonly Stack<List<int>> spare; //Field offset: 0x90
		public readonly List<List<int>> pieces; //Field offset: 0x98
		public readonly List<Vector3> verts; //Field offset: 0xA0
		public readonly List<Vector3> norms; //Field offset: 0xA8
		public readonly List<Vector2> uvs; //Field offset: 0xB0
		public readonly List<int> meat; //Field offset: 0xB8
		public readonly Dictionary<int, int> outer; //Field offset: 0xC0
		public readonly Dictionary<int, int> inner; //Field offset: 0xC8
		public readonly List<ValueTuple<int, List<int>>> bySub; //Field offset: 0xD0

		public Scratch() { }

		public void Give(List<int> l) { }

		public void Ready(int n, int t) { }

		public List<int> Take() { }

	}

	private static readonly List<GameObject> about; //Field offset: 0x0
	private static float lastSpray; //Field offset: 0x8
	private static readonly List<Job> coming; //Field offset: 0x10
	private static readonly ProfilerMarker ShatterMark; //Field offset: 0x18
	private static readonly ProfilerMarker MakeMark; //Field offset: 0x20
	public static double BakeMs; //Field offset: 0x28
	public static double SplitMs; //Field offset: 0x30
	public static double BuildMs; //Field offset: 0x38
	public static double SprayMs; //Field offset: 0x40
	public static int IgnoredPairs; //Field offset: 0x48
	private static int <LastMade>k__BackingField; //Field offset: 0x4C
	private static Mesh bakeInto; //Field offset: 0x50
	private static readonly List<Vector3> readAt; //Field offset: 0x58
	private static readonly List<Vector3> readFaces; //Field offset: 0x60
	private static readonly List<Vector2> readPhoto; //Field offset: 0x68
	private static readonly List<int> readCorners; //Field offset: 0x70
	private static readonly Dictionary<int, Stack<Vector3[]>> v3Spare; //Field offset: 0x78
	private static readonly Dictionary<int, Stack<Vector2[]>> v2Spare; //Field offset: 0x80
	private static readonly Stack<List<ValueTuple<int, int, int, int>>> allSpare; //Field offset: 0x88
	private static readonly Dictionary<Texture2D, ValueTuple<Texture2D, int>> furs; //Field offset: 0x90
	private static readonly ConcurrentBag<Scratch> scratches; //Field offset: 0x98

	public static IReadOnlyList<GameObject> About
	{
		 get { } //Length: 88
	}

	public static int LastMade
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static bool Pending
	{
		 get { } //Length: 120
	}

	private static GillaShatter() { }

	internal static void <Split>g__Corner|54_13(Vector3 q, ref <>c__DisplayClass54_0 unnamed_param_1, ref <>c__DisplayClass54_2 unnamed_param_2) { }

	internal static void <Split>g__Count|54_9(long e, ref <>c__DisplayClass54_0 unnamed_param_1) { }

	internal static long <Split>g__Edge|54_1(int a, int b, ref <>c__DisplayClass54_0 unnamed_param_2) { }

	internal static Vector3 <Split>g__In|54_0(int i, bool thin, ref <>c__DisplayClass54_0 unnamed_param_2) { }

	internal static int <Split>g__Inner|54_8(int i, ref <>c__DisplayClass54_0 unnamed_param_1, ref <>c__DisplayClass54_1 unnamed_param_2) { }

	internal static void <Split>g__Join|54_4(long e, int t, ref <>c__DisplayClass54_0 unnamed_param_2) { }

	internal static Vector2 <Split>g__Meat|54_6(Vector3 q) { }

	internal static int <Split>g__Outer|54_7(int i, ref <>c__DisplayClass54_0 unnamed_param_1) { }

	internal static float <Split>g__R|54_2(ref <>c__DisplayClass54_0 unnamed_param_0) { }

	internal static int <Split>g__Root|54_3(int x, ref <>c__DisplayClass54_0 unnamed_param_1) { }

	internal static void <Split>g__Side|54_10(int u, int v, ref <>c__DisplayClass54_0 unnamed_param_2, ref <>c__DisplayClass54_1 unnamed_param_3) { }

	internal static List<int> <Split>g__SubFor|54_11(int sub, ref <>c__DisplayClass54_0 unnamed_param_1) { }

	internal static void <Volume>g__Add|55_0(List<int> t, ref <>c__DisplayClass55_0 unnamed_param_1) { }

	private static Vector3 Along(Vector3[] at, Vector3 mean) { }

	private static Material[] Copies(Job job, GillaShardSet set) { }

	internal static void Forget(GameObject chunk) { }

	private static void Fresh() { }

	public static IReadOnlyList<GameObject> get_About() { }

	public static int get_LastMade() { }

	public static bool get_Pending() { }

	private static void GiveBack(Job job) { }

	private static void Keep(Dictionary<int, Stack<T[]>> spare, T[] a) { }

	private static void Make(Job job, List<Chunk> chunks) { }

	private static Material[] MaterialsOf(Job job, Chunk c, Material[] mine) { }

	private static Mesh MeshOf(Job job, Chunk c) { }

	private static Texture Own(Texture2D fur, GillaShardSet set) { }

	public static void Part(SkinnedMeshRenderer skin, Material[] outside, Vector3 from, Vector3 push, int many, float inward, int seed, AudioClip[] thuds, List<Collider> notWith, Material blood, Vector3 patchAt = null, float patchRadius = null) { }

	public static List<Renderer> Practice(SkinnedMeshRenderer skin, Material[] outside, Transform under) { }

	internal static void Pump() { }

	private static Job Read(SkinnedMeshRenderer skin, Material[] outside, Vector3 from, Vector3 push, int many, float inward, int seed, AudioClip[] thuds, List<Collider> notWith, Vector3 patchAt, float patchRadius) { }

	internal static void Release(Texture2D fur) { }

	private static T[] Rent(Dictionary<int, Stack<T[]>> spare, int n) { }

	private static void set_LastMade(int value) { }

	private static List<Chunk> Split(Job job, Scratch s) { }

	private static List<Chunk> Split(Job job) { }

	private static float Volume(List<Vector3> at, List<ValueTuple<int, List<int>>> subs, List<int> rest) { }

}

