//Type is in global namespace

public static class GillaStains
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Piece> <>9__39_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Pump>b__39_0(Piece p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public Job j; //Field offset: 0x10

		public <>c__DisplayClass39_0() { }

		internal void <Pump>b__1(Task _) { }

	}

	private struct Blot
	{
		public Vector3 a; //Field offset: 0x0
		public Vector3 b; //Field offset: 0xC
		public Vector3 faces; //Field offset: 0x18
		public float abX; //Field offset: 0x24
		public float abY; //Field offset: 0x28
		public float abZ; //Field offset: 0x2C
		public float ab2; //Field offset: 0x30
		public float ra; //Field offset: 0x34
		public float rb; //Field offset: 0x38
		public int channel; //Field offset: 0x3C

	}

	public class Job
	{
		public Sheet sheet; //Field offset: 0x10
		public List<Piece> pieces; //Field offset: 0x18
		public Vector3 point; //Field offset: 0x20
		public Vector3 to; //Field offset: 0x2C
		public float radius; //Field offset: 0x38
		public float reach; //Field offset: 0x3C
		public float strength; //Field offset: 0x40
		public float big; //Field offset: 0x44
		public bool line; //Field offset: 0x48
		public Stuff stuff; //Field offset: 0x4C
		public int seed; //Field offset: 0x50

		public Job() { }

	}

	public class Piece
	{
		public Mesh mesh; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public Shape shape; //Field offset: 0x20
		public Matrix4x4[] bones; //Field offset: 0x28
		public Vector3[] at; //Field offset: 0x30
		public Vector3[] faces; //Field offset: 0x38

		public Piece() { }

	}

	public class Shape
	{
		public Vector3[] at; //Field offset: 0x10
		public Vector3[] faces; //Field offset: 0x18
		public Vector2[] uv; //Field offset: 0x20
		public BoneWeight[] weights; //Field offset: 0x28
		public Matrix4x4[] binds; //Field offset: 0x30
		public int[] tris; //Field offset: 0x38
		public int[] fur; //Field offset: 0x40

		public Shape() { }

	}

	public class Sheet
	{
		public Texture2D map; //Field offset: 0x10
		public readonly byte[] pixels; //Field offset: 0x18
		public int users; //Field offset: 0x20
		public int working; //Field offset: 0x24
		public bool changed; //Field offset: 0x28
		public bool egg; //Field offset: 0x29
		public float nextFade; //Field offset: 0x2C
		public float fadeOver; //Field offset: 0x30

		public Sheet() { }

	}

	public enum Stuff : int
	{
		Blood = null,
		Yolk = null,
	}

	public const int Size = null; //Field offset: 0x0
	private const float EggLasts = null; //Field offset: 0x0
	private const float FadeEvery = null; //Field offset: 0x0
	private const int MostSpare = null; //Field offset: 0x0
	private static readonly List<Sheet> sheets; //Field offset: 0x0
	private const int Across = null; //Field offset: 0x0
	private static readonly Stack<Sheet> spare; //Field offset: 0x8
	private static readonly Dictionary<Texture, Sheet> ofMap; //Field offset: 0x10
	private static readonly Queue<Job> waiting; //Field offset: 0x18
	private static readonly Dictionary<string, Shape> shapes; //Field offset: 0x20
	private static readonly Dictionary<Mesh, string> shapeNames; //Field offset: 0x28
	private static Task queue; //Field offset: 0x30
	private static bool noiseLaid; //Field offset: 0x38
	private static readonly int NoiseId; //Field offset: 0x3C
	private static readonly ProfilerMarker SendMark; //Field offset: 0x40
	private static readonly ProfilerMarker ReadMark; //Field offset: 0x48
	private static readonly ProfilerMarker PaintMark; //Field offset: 0x50
	private static Blot[] blots; //Field offset: 0x58
	private static Vector4[] blotBalls; //Field offset: 0x60
	private static int blotCount; //Field offset: 0x68
	private static readonly List<int> nearBlots; //Field offset: 0x70
	private static readonly List<int>[] squares; //Field offset: 0x78
	private static readonly List<int> usedSquares; //Field offset: 0x80
	private static Vector3[][] posedAt; //Field offset: 0x88
	private static Vector3[][] posedFaces; //Field offset: 0x90
	private static float[] upTo; //Field offset: 0x98
	private static int[] upToPiece; //Field offset: 0xA0
	private static int[] upToTri; //Field offset: 0xA8
	private static Matrix4x4[] skinning; //Field offset: 0xB0

	private static GillaStains() { }

	public static void Add(Job j) { }

	private static void Add(Vector3 a, Vector3 b, float ra, float rb, Vector3 faces, int channel) { }

	private static void Draw(Job j) { }

	private static void Fade(Sheet s) { }

	public static void Finish() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	private static void Landed(Job j, Random rng) { }

	private static void Landing(Job j, Random rng, int many, float all, out Piece p, out Vector3 at, out Vector3 faces) { }

	public static void LayNoise() { }

	private static void Lobed(Piece p, Vector3 at, Vector3 faces, float r, int channel, Random rng) { }

	public static Sheet NewSheet() { }

	public static Sheet OfMap(Texture map) { }

	public static void Paint(Job j) { }

	public static void Pose(Piece p, int index) { }

	public static void Pump() { }

	private static float Rand(Random rng, float lo, float hi) { }

	private static void Rasterise(Job j, byte[] px, Vector2 u0, Vector2 u1, Vector2 u2, Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc) { }

	private static bool Read(Job j, ref bool readOne) { }

	private static void Runs(Piece p, Vector3 from, Vector3 faces, float r, float each, int steps, int channel, Random rng) { }

	private static void Scratched(Job j, Random rng) { }

	public static void Send(Sheet s) { }

	private static Vector3 Sideways(Vector3 faces, Random rng) { }

	private static void Snap(Piece p, ref Vector3 at, out Vector3 faces) { }

	private static int Square(float at, float from, float square) { }

	private static void Thrown(Piece p, Vector3 at, Vector3 faces, float r, int many, int channel, float big, Random rng) { }

	private static void Thrown(Job j, Random rng) { }

	private static void Work(Job j) { }

}

