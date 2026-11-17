namespace UnityEngine.ProBuilder;

public sealed class WingedEdge : IComparable<TKey>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Face, bool> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <SetAutoUV>b__0_0(Face x) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WingedEdge, Edge> <>9__32_1; //Field offset: 0x8
		public static Converter<Edge, int> <>9__32_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Edge <SortCommonIndexesByAdjacency>b__32_1(WingedEdge y) { }

		internal int <SortCommonIndexesByAdjacency>b__32_2(Edge x) { }

	}

	private static readonly Dictionary<Edge, WingedEdge> k_OppositeEdgeDictionary; //Field offset: 0x0
	[CompilerGenerated]
	private EdgeLookup <edge>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Face <face>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private WingedEdge <next>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private WingedEdge <previous>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private WingedEdge <opposite>k__BackingField; //Field offset: 0x38

	public EdgeLookup edge
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Face face
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WingedEdge next
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WingedEdge opposite
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public WingedEdge previous
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static WingedEdge() { }

	private WingedEdge() { }

	public int Count() { }

	public bool Equals(WingedEdge other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public EdgeLookup get_edge() { }

	[CompilerGenerated]
	public Face get_face() { }

	[CompilerGenerated]
	public WingedEdge get_next() { }

	[CompilerGenerated]
	public WingedEdge get_opposite() { }

	[CompilerGenerated]
	public WingedEdge get_previous() { }

	public WingedEdge GetAdjacentEdgeWithCommonIndex(int common) { }

	public override int GetHashCode() { }

	public static Dictionary<int, List<WingedEdge>> GetSpokes(List<WingedEdge> wings) { }

	public static List<WingedEdge> GetWingedEdges(ProBuilderMesh mesh, bool oneWingPerFace = null) { }

	public static List<WingedEdge> GetWingedEdges(ProBuilderMesh mesh, IEnumerable<Face> faces, bool oneWingPerFace = null) { }

	internal static int[] MakeQuad(WingedEdge left, WingedEdge right) { }

	[CompilerGenerated]
	private void set_edge(EdgeLookup value) { }

	[CompilerGenerated]
	private void set_face(Face value) { }

	[CompilerGenerated]
	private void set_next(WingedEdge value) { }

	[CompilerGenerated]
	private void set_opposite(WingedEdge value) { }

	[CompilerGenerated]
	private void set_previous(WingedEdge value) { }

	internal static List<int> SortCommonIndexesByAdjacency(List<WingedEdge> wings, HashSet<int> common) { }

	public static List<Edge> SortEdgesByAdjacency(Face face) { }

	public static void SortEdgesByAdjacency(List<Edge> edges) { }

	public override string ToString() { }

}

