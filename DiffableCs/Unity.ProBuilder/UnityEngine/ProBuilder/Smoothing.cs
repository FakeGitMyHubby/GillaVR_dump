namespace UnityEngine.ProBuilder;

public static class Smoothing
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<int, int>, bool> <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <SortedRemoveAndShift>b__26_0(KeyValuePair<int, int> x) { }

	}

	internal const int smoothingGroupNone = null; //Field offset: 0x0
	internal const int smoothRangeMin = null; //Field offset: 0x0
	internal const int smoothRangeMax = null; //Field offset: 0x0

	public static void ApplySmoothingGroups(ProBuilderMesh mesh, IEnumerable<Face> faces, float angleThreshold) { }

	internal static void ApplySmoothingGroups(ProBuilderMesh mesh, IEnumerable<Face> faces, float angleThreshold, Vector3[] normals) { }

	private static bool FindSoftEdgesRecursive(Vector3[] normals, WingedEdge wing, float angleThreshold, HashSet<Face> processed) { }

	private static int GetNextUnusedSmoothingGroup(int start, HashSet<int> used) { }

	public static int GetUnusedSmoothingGroup(ProBuilderMesh mesh) { }

	public static bool IsSmooth(int index) { }

	private static bool IsSoftEdge(Vector3[] normals, EdgeLookup left, EdgeLookup right, float threshold) { }

}

