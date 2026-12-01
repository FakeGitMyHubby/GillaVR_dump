namespace UnityEngine.ProBuilder;

internal static class EdgeUtility
{
	private sealed class <>c__DisplayClass16_0
	{
		public Dictionary<int, int> lookup; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal EdgeLookup <GetEdgeLookup>b__0(Edge x) { }

	}


	internal static int[] AllTriangles(Edge[] edges) { }

	internal static bool Contains(Edge[] edges, Edge edge) { }

	internal static bool Contains(Edge[] edges, int x, int y) { }

	internal static Edge GetEdgeWithSharedVertexHandles(ProBuilderMesh mesh, Edge edge) { }

	internal static Face GetFace(ProBuilderMesh mesh, Edge edge) { }

	public static Edge GetSharedVertexHandleEdge(ProBuilderMesh mesh, Edge edge) { }

	public static IEnumerable<Edge> GetSharedVertexHandleEdges(ProBuilderMesh mesh, IEnumerable<Edge> edges) { }

	internal static int IndexOf(ProBuilderMesh mesh, IList<Edge> edges, Edge edge) { }

	public static bool ValidateEdge(ProBuilderMesh mesh, Edge edge, out SimpleTuple<Face, Edge> validEdge) { }

}

