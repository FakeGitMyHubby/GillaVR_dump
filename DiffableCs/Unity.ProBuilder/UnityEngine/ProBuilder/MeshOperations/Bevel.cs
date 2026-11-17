namespace UnityEngine.ProBuilder.MeshOperations;

public static class Bevel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FaceRebuildData, Face> <>9__0_0; //Field offset: 0x8
		public static Func<SimpleTuple<FaceRebuildData, List<int>>, int> <>9__0_6; //Field offset: 0x10
		public static Func<FaceRebuildData, Face> <>9__0_1; //Field offset: 0x18
		public static Func<FaceRebuildData, Face> <>9__0_2; //Field offset: 0x20
		public static Func<FaceRebuildData, Face> <>9__0_3; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal Face <BevelEdges>b__0_0(FaceRebuildData x) { }

		internal Face <BevelEdges>b__0_1(FaceRebuildData x) { }

		internal Face <BevelEdges>b__0_2(FaceRebuildData x) { }

		internal Face <BevelEdges>b__0_3(FaceRebuildData x) { }

		internal int <BevelEdges>b__0_6(SimpleTuple<FaceRebuildData, List<int>> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public Dictionary<Face, List<int>> ignore; //Field offset: 0x10
		public SharedVertex[] sharedIndexes; //Field offset: 0x18
		public Func<int, int> <>9__7; //Field offset: 0x20
		public Func<int, int> <>9__8; //Field offset: 0x28

		public <>c__DisplayClass0_0() { }

		internal int <BevelEdges>b__7(int x) { }

		internal int <BevelEdges>b__8(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		public EdgeLookup lup; //Field offset: 0x10

		public <>c__DisplayClass0_1() { }

		internal bool <BevelEdges>b__4(WingedEdge x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public int delCount; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal Edge <AppendVerticesToEdge>b__0(EdgeLookup x) { }

	}

	private static readonly int[] k_BridgeIndexesTri; //Field offset: 0x0

	private static Bevel() { }

	public static List<Face> BevelEdges(ProBuilderMesh mesh, IList<Edge> edges, float amount) { }

	private static List<FaceRebuildData> GetBridgeFaces(IList<Vertex> vertices, WingedEdge left, WingedEdge right, Dictionary<int, List<SimpleTuple<FaceRebuildData, List<int>>>> holes) { }

	private static Edge GetLeadingEdge(WingedEdge wing, int common) { }

	private static void SlideEdge(IList<Vertex> vertices, WingedEdge we, float amount) { }

}

