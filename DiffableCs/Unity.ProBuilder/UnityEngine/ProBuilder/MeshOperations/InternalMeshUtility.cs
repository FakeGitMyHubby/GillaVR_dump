namespace UnityEngine.ProBuilder.MeshOperations;

internal static class InternalMeshUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FaceRebuildData, Face> <>9__3_0; //Field offset: 0x8
		public static Func<Face, int> <>9__4_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Face <DetachFaces>b__3_0(FaceRebuildData x) { }

		internal int <ExtrudePerFace>b__4_0(Face x) { }

	}


	internal static Vector3 AverageNormalWithIndexes(SharedVertex shared, int[] all, IList<Vector3> norm) { }

	public static ProBuilderMesh CreateMeshWithTransform(Transform t, bool preserveFaces) { }

	internal static void FilterUnusedSubmeshIndexes(ProBuilderMesh mesh) { }

	public static bool ResetPbObjectWithMeshFilter(ProBuilderMesh pb, bool preserveFaces) { }

}

