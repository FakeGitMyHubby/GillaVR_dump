namespace UnityEngine.ProBuilder;

public static class Projection
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass178_0
	{
		public int i; //Field offset: 0x10

		public <>c__DisplayClass178_0() { }

		internal bool <UnusedElementGroup>b__0(Face element) { }

	}


	public static Plane FindBestPlane(IList<Vector3> points, IList<int> indexes = null) { }

	internal static Plane FindBestPlane(ProBuilderMesh mesh, int textureGroup) { }

	internal static Vector3 GetTangentToAxis(ProjectionAxis axis) { }

	public static Vector2[] PlanarProject(IList<Vector3> positions, IList<int> indexes = null) { }

	public static Vector2[] PlanarProject(IList<Vector3> positions, IList<int> indexes, Vector3 direction) { }

	internal static void PlanarProject(IList<Vector3> positions, IList<int> indexes, Vector3 direction, List<Vector2> results) { }

	internal static void PlanarProject(ProBuilderMesh mesh, int textureGroup, AutoUnwrapSettings unwrapSettings) { }

	internal static void PlanarProject(ProBuilderMesh mesh, Face face, Vector3 projection = null) { }

	internal static Vector3 ProjectionAxisToVector(ProjectionAxis axis) { }

	internal static IList<Vector2> Sort(IList<Vector2> verts, SortMethod method = null) { }

	internal static Vector2[] SphericalProject(IList<Vector3> vertices, IList<int> indexes = null) { }

	internal static ProjectionAxis VectorToProjectionAxis(Vector3 direction) { }

}

