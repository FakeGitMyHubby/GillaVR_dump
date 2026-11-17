namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
public static class SurfaceTopology
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Triangle triangle; //Field offset: 0x10
		public Func<Triangle, bool> <>9__0; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal bool <CollectFaceGroups>b__0(Triangle x) { }

	}


	private static List<FaceRebuildData> BreakFaceIntoTris(Face face, List<Vertex> vertices, Dictionary<int, int> lookup) { }

	[Extension]
	public static ActionResult ConformNormals(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	internal static ActionResult ConformOppositeNormal(WingedEdge source) { }

	[Extension]
	public static bool FlipEdge(ProBuilderMesh mesh, Face face) { }

	private static Edge GetCommonEdgeInWindingOrder(WingedEdge wing) { }

	private static void GetWindingFlags(WingedEdge edge, bool flag, Dictionary<Face, bool> flags) { }

	[Extension]
	public static WindingOrder GetWindingOrder(ProBuilderMesh mesh, Face face) { }

	private static WindingOrder GetWindingOrder(IList<Vertex> vertices, IList<int> indexes) { }

	public static WindingOrder GetWindingOrder(IList<Vector2> points) { }

	internal static void MatchNormal(Face source, Face target, Dictionary<int, int> lookup) { }

	[Extension]
	public static Face[] ToTriangles(ProBuilderMesh mesh, IList<Face> faces) { }

}

