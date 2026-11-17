namespace UnityEngine.ProBuilder.MeshOperations;

[Extension]
public static class QuadUtility
{

	private static Face GetBestQuadConnection(WingedEdge wing, Dictionary<EdgeLookup, float> connections) { }

	[Extension]
	private static float GetQuadScore(ProBuilderMesh mesh, WingedEdge left, WingedEdge right, float normalThreshold = null) { }

	[Extension]
	public static List<Face> ToQuads(ProBuilderMesh mesh, IList<Face> faces, bool smoothing = null) { }

}

