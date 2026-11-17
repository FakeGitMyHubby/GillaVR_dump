namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
public static class DeleteElements
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Face, IEnumerable<int>> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<int> <DeleteFaces>b__3_0(Face x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public List<int> sorted; //Field offset: 0x10
		public int[] offset; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal bool <DeleteVertices>b__0(KeyValuePair<int, int> x) { }

		internal KeyValuePair<int, int> <DeleteVertices>b__1(KeyValuePair<int, int> y) { }

		internal bool <DeleteVertices>b__2(KeyValuePair<int, int> x) { }

		internal KeyValuePair<int, int> <DeleteVertices>b__3(KeyValuePair<int, int> y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public HashSet<int> appended; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <Connect>b__3(Edge x) { }

	}


	[Extension]
	public static int[] DeleteFace(ProBuilderMesh mesh, Face face) { }

	[Extension]
	public static int[] DeleteFaces(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	[Extension]
	public static int[] DeleteFaces(ProBuilderMesh mesh, IList<int> faceIndexes) { }

	[Extension]
	public static void DeleteVertices(ProBuilderMesh mesh, IEnumerable<int> distinctIndexes) { }

	[EditorBrowsable(1)]
	[Extension]
	[Obsolete("Use MeshValidation.RemoveDegenerateTriangles")]
	public static int[] RemoveDegenerateTriangles(ProBuilderMesh mesh) { }

	[EditorBrowsable(1)]
	[Extension]
	[Obsolete("Use MeshValidation.RemoveUnusedVertices")]
	public static int[] RemoveUnusedVertices(ProBuilderMesh mesh) { }

}

