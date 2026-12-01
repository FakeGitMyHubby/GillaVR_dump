namespace UnityEngine.ProBuilder.MeshOperations;

public static class VertexEditing
{

	private static Edge AlignEdgeWithDirection(EdgeLookup edge, int commonIndex) { }

	internal static FaceRebuildData ExplodeVertex(IList<Vertex> vertices, IList<SimpleTuple<WingedEdge, int>> edgeAndCommonIndex, float distance, out Dictionary<int, List<int>> appendedVertices) { }

	public static int MergeVertices(ProBuilderMesh mesh, int[] indexes, bool collapseToFirst = null) { }

	public static void SplitVertices(ProBuilderMesh mesh, Edge edge) { }

	public static void SplitVertices(ProBuilderMesh mesh, IEnumerable<int> vertices) { }

	public static int[] WeldVertices(ProBuilderMesh mesh, IEnumerable<int> indexes, float neighborRadius) { }

}

