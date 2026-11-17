namespace UnityEngine.ProBuilder.MeshOperations;

internal static class Triangulation
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FaceRebuildData, Face> <>9__0_0; //Field offset: 0x8
		public static Func<Vertex, Vector3> <>9__3_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Vector3 <GetWindingOrder>b__3_0(Vertex x) { }

		internal Face <ToTriangles>b__0_0(FaceRebuildData x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public int index; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal TriangulationPoint <Triangulate>b__0(Vector2 x) { }

		internal PolygonPoint <Triangulate>b__1(Vector2 x) { }

	}

	private static TriangulationContext s_TriangulationContext; //Field offset: 0x0

	private static TriangulationContext triangulationContext
	{
		 get { } //Length: 156
	}

	private static TriangulationContext get_triangulationContext() { }

	public static bool SortAndTriangulate(IList<Vector2> points, out List<int> indexes, bool convex = null) { }

	public static bool Triangulate(IList<Vector2> points, out List<int> indexes, bool convex = null) { }

	public static bool Triangulate(IList<Vector2> points, IList<IList<Vector2>> holes, out List<int> indexes) { }

	public static bool TriangulateVertices(IList<Vertex> vertices, out List<int> triangles, bool unordered = null, bool convex = null) { }

	public static bool TriangulateVertices(Vector3[] vertices, out List<int> triangles, Vector3[][] holes = null) { }

	public static bool TriangulateVertices(Vector3[] vertices, out List<int> triangles, bool unordered = null, bool convex = null) { }

}

