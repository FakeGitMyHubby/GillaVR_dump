namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
public static class ExtrudeElements
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public HashSet<int> common; //Field offset: 0x10
		public Func<WingedEdge, bool> <>9__1; //Field offset: 0x18
		public Func<WingedEdge, bool> <>9__2; //Field offset: 0x20

		public <>c__DisplayClass27_0() { }

		internal bool <FindHoles>b__1(WingedEdge w) { }

		internal bool <FindHoles>b__2(WingedEdge w) { }

	}


	[Extension]
	public static List<Face> DetachFaces(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Extension]
	public static List<Face> DetachFaces(ProBuilderMesh mesh, IEnumerable<Face> faces, bool deleteSourceFaces) { }

	[Extension]
	public static Face[] Extrude(ProBuilderMesh mesh, IEnumerable<Face> faces, ExtrudeMethod method, float distance) { }

	[Extension]
	public static Edge[] Extrude(ProBuilderMesh mesh, IEnumerable<Edge> edges, float distance, bool extrudeAsGroup, bool enableManifoldExtrude) { }

	private static Face[] ExtrudeAsGroups(ProBuilderMesh mesh, IEnumerable<Face> faces, bool compensateAngleVertexDistance, float distance) { }

	private static Face[] ExtrudePerFace(ProBuilderMesh pb, IEnumerable<Face> faces, float distance) { }

	private static List<HashSet<Face>> GetFaceGroups(List<WingedEdge> wings) { }

	private static Dictionary<EdgeLookup, Face> GetPerimeterEdges(HashSet<Face> faces, Dictionary<int, int> lookup) { }

}

