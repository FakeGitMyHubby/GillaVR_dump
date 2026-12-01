namespace UnityEngine.ProBuilder;

public static class VertexPositioning
{
	private static List<int> s_CoincidentVertices; //Field offset: 0x0

	private static VertexPositioning() { }

	public static void SetSharedVertexPosition(ProBuilderMesh mesh, int sharedVertexHandle, Vector3 position) { }

	internal static void SetSharedVertexValues(ProBuilderMesh mesh, int sharedVertexHandle, Vertex vertex) { }

	public static void TranslateVertices(ProBuilderMesh mesh, IEnumerable<int> indexes, Vector3 offset) { }

	public static void TranslateVertices(ProBuilderMesh mesh, IEnumerable<Edge> edges, Vector3 offset) { }

	public static void TranslateVertices(ProBuilderMesh mesh, IEnumerable<Face> faces, Vector3 offset) { }

	private static void TranslateVerticesInternal(ProBuilderMesh mesh, IEnumerable<int> indices, Vector3 offset) { }

	public static void TranslateVerticesInWorldSpace(ProBuilderMesh mesh, int[] indexes, Vector3 offset) { }

	internal static void TranslateVerticesInWorldSpace(ProBuilderMesh mesh, int[] indexes, Vector3 offset, float snapValue, bool snapAxisOnly) { }

	public static Vector3[] VerticesInWorldSpace(ProBuilderMesh mesh) { }

}

