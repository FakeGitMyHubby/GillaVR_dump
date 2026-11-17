namespace UnityEngine.ProBuilder.MeshOperations;

public static class MergeElements
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Mesh, Vector3[]> <>9__1_0; //Field offset: 0x8
		public static Func<Mesh, Color[]> <>9__1_1; //Field offset: 0x10
		public static Func<Mesh, Vector2[]> <>9__1_2; //Field offset: 0x18
		public static Func<Mesh, Vector3[]> <>9__2_0; //Field offset: 0x20
		public static Func<Mesh, Color[]> <>9__2_1; //Field offset: 0x28
		public static Func<Mesh, Vector2[]> <>9__2_2; //Field offset: 0x30
		public static Func<bool, bool> <>9__3_0; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal Vector3[] <CreateMeshWithTransform>b__1_0(Mesh x) { }

		internal Color[] <CreateMeshWithTransform>b__1_1(Mesh x) { }

		internal Vector2[] <CreateMeshWithTransform>b__1_2(Mesh x) { }

		internal bool <FilterUnusedSubmeshIndexes>b__3_0(bool x) { }

		internal Vector3[] <ResetPbObjectWithMeshFilter>b__2_0(Mesh x) { }

		internal Color[] <ResetPbObjectWithMeshFilter>b__2_1(Mesh x) { }

		internal Vector2[] <ResetPbObjectWithMeshFilter>b__2_2(Mesh x) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Face, IEnumerable<int>> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<int> <Merge>b__1_0(Face x) { }

	}


	internal static void CollapseCoincidentVertices(ProBuilderMesh mesh, IEnumerable<Face> faces) { }

	public static Face Merge(ProBuilderMesh target, IEnumerable<Face> faces) { }

	public static List<Face> MergePairs(ProBuilderMesh target, IEnumerable<SimpleTuple<Face, Face>> pairs, bool collapseCoincidentVertices = null) { }

}

