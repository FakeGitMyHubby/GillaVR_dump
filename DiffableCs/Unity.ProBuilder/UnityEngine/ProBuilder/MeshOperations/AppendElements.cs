namespace UnityEngine.ProBuilder.MeshOperations;

public static class AppendElements
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Vector3[], int> <>9__8_0; //Field offset: 0x8
		public static Func<Vertex, Vector3> <>9__10_0; //Field offset: 0x10
		public static Func<Vertex, Vector3> <>9__10_1; //Field offset: 0x18
		public static Func<FaceRebuildData, Face> <>9__18_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal int <CreateShapeFromPolygon>b__8_0(Vector3[] arr) { }

		internal Vector3 <FaceWithVerticesAndHole>b__10_0(Vertex v) { }

		internal Vector3 <FaceWithVerticesAndHole>b__10_1(Vertex v) { }

		internal Face <InsertVertexInFace>b__18_0(FaceRebuildData f) { }

	}

	private sealed class <>c__DisplayClass32_0
	{
		public HashSet<int> common; //Field offset: 0x10

		public <>c__DisplayClass32_0() { }

		internal bool <SortCommonIndexesByAdjacency>b__0(WingedEdge x) { }

	}


	internal static Face AppendFace(ProBuilderMesh mesh, Vector3[] positions, Color[] colors, Vector2[] uv0s, Vector4[] uv2s, Vector4[] uv3s, Face face, int[] common) { }

	public static Face[] AppendFaces(ProBuilderMesh mesh, Vector3[][] positions, Color[][] colors, Vector2[][] uvs, Face[] faces, int[][] shared) { }

	public static List<Edge> AppendVerticesToEdge(ProBuilderMesh mesh, IList<Edge> edges, int count) { }

	public static List<Edge> AppendVerticesToEdge(ProBuilderMesh mesh, Edge edge, int count) { }

	public static Face AppendVerticesToFace(ProBuilderMesh mesh, Face face, Vector3[] points) { }

	public static Face AppendVerticesToFace(ProBuilderMesh mesh, Face face, Vector3[] points, bool insertOnEdge) { }

	public static Face Bridge(ProBuilderMesh mesh, Edge a, Edge b, bool allowNonManifoldGeometry = null) { }

	internal static void ClearAndRefreshMesh(ProBuilderMesh mesh) { }

	public static Face CreatePolygon(ProBuilderMesh mesh, IList<int> indexes, bool unordered) { }

	public static Face CreatePolygonWithHole(ProBuilderMesh mesh, IList<int> indexes, IList<IList<int>> holes) { }

	public static ActionResult CreateShapeFromPolygon(PolyShape poly) { }

	public static ActionResult CreateShapeFromPolygon(ProBuilderMesh mesh, IList<Vector3> points, float extrude, bool flipNormals) { }

	public static ActionResult CreateShapeFromPolygon(ProBuilderMesh mesh, IList<Vector3> points, float extrude, bool flipNormals, Vector3 cameraLookAt, IList<IList<Vector3>> holePoints = null) { }

	public static ActionResult CreateShapeFromPolygon(ProBuilderMesh mesh, IList<Vector3> points, float extrude, bool flipNormals, IList<IList<Vector3>> holePoints) { }

	public static void DuplicateAndFlip(ProBuilderMesh mesh, Face[] faces) { }

	internal static FaceRebuildData FaceWithVertices(List<Vertex> vertices, bool unordered = null) { }

	internal static FaceRebuildData FaceWithVerticesAndHole(List<Vertex> borderVertices, List<List<Vertex>> holes) { }

	public static Face[] InsertVertexInFace(ProBuilderMesh mesh, Face face, Vector3 point) { }

	public static Vertex InsertVertexInMesh(ProBuilderMesh mesh, Vector3 point, Vector3 normal) { }

	public static Vertex InsertVertexOnEdge(ProBuilderMesh mesh, Edge originalEdge, Vector3 point) { }

	internal static List<FaceRebuildData> TentCapWithVertices(List<Vertex> path) { }

}

