namespace UnityEngine.ProBuilder.MeshOperations;

public static class MeshValidation
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Vertex, Vector3> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Vector3 <Import>b__9_0(Vertex x) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Triangle, IEnumerable<int>> <>9__4_0; //Field offset: 0x8
		public static Func<Triangle, IEnumerable<int>> <>9__4_1; //Field offset: 0x10
		public static Func<Face, IEnumerable<int>> <>9__7_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<int> <EnsureFacesAreComposedOfContiguousTriangles>b__4_0(Triangle x) { }

		internal IEnumerable<int> <EnsureFacesAreComposedOfContiguousTriangles>b__4_1(Triangle x) { }

		internal IEnumerable<int> <RemoveUnusedVertices>b__7_0(Face x) { }

	}

	private sealed class <>c__DisplayClass10_0
	{
		public ProBuilderMesh mesh; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <RebuildSelectionIndexes>b__0(Face x) { }

	}

	private enum AttributeValidationStrategy : int
	{
		Resize = null,
		Nullify = null,
	}


	internal static List<List<Triangle>> CollectFaceGroups(ProBuilderMesh mesh, Face face) { }

	public static bool ContainsDegenerateTriangles(ProBuilderMesh mesh) { }

	public static bool ContainsDegenerateTriangles(ProBuilderMesh mesh, IList<Face> faces) { }

	public static bool ContainsDegenerateTriangles(ProBuilderMesh mesh, Face face) { }

	public static bool ContainsNonContiguousTriangles(ProBuilderMesh mesh, Face face) { }

	private static void EnsureArraySize(ref T2[] attribute, int expectedVertexCount, AttributeValidationStrategy strategy = null, T2 fill = null) { }

	public static List<Face> EnsureFacesAreComposedOfContiguousTriangles(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	private static void EnsureListSize(ref List<T3> attribute, int expectedVertexCount, AttributeValidationStrategy strategy = null, T3 fill = null) { }

	internal static bool EnsureMeshIsValid(ProBuilderMesh mesh, out int removedVertices) { }

	private static void EnsureRealNumbers(IList<Vector4> attribute) { }

	private static void EnsureRealNumbers(IList<Vector3> attribute) { }

	private static void EnsureRealNumbers(IList<Vector2> attribute) { }

	private static void EnsureValidAttributes(ProBuilderMesh mesh) { }

	internal static List<Edge> RebuildEdges(IEnumerable<Edge> edges, List<int> removed) { }

	internal static List<int> RebuildIndexes(IEnumerable<int> indices, List<int> removed) { }

	internal static void RebuildSelectionIndexes(ProBuilderMesh mesh, ref Face[] faces, ref Edge[] edges, ref int[] indices, IEnumerable<int> removed) { }

	public static bool RemoveDegenerateTriangles(ProBuilderMesh mesh, List<int> removed = null) { }

	public static bool RemoveUnusedVertices(ProBuilderMesh mesh, List<int> removed = null) { }

}

