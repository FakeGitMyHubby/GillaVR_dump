namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
public static class VertexEditing
{

	private static Edge AlignEdgeWithDirection(EdgeLookup edge, int commonIndex) { }

	internal static FaceRebuildData ExplodeVertex(IList<Vertex> vertices, IList<SimpleTuple<WingedEdge, int>> edgeAndCommonIndex, float distance, out Dictionary<int, List<int>> appendedVertices) { }

	[Extension]
	public static int MergeVertices(ProBuilderMesh mesh, int[] indexes, bool collapseToFirst = null) { }

	[Extension]
	public static void SplitVertices(ProBuilderMesh mesh, Edge edge) { }

	[Extension]
	public static void SplitVertices(ProBuilderMesh mesh, IEnumerable<int> vertices) { }

	[Extension]
	public static int[] WeldVertices(ProBuilderMesh mesh, IEnumerable<int> indexes, float neighborRadius) { }

}

