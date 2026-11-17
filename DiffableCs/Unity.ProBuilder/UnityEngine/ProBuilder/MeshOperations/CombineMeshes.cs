namespace UnityEngine.ProBuilder.MeshOperations;

public static class CombineMeshes
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_2
	{
		public int c; //Field offset: 0x10
		public <>c__DisplayClass0_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass0_2() { }

		internal bool <BevelEdges>b__5(WingedEdge x) { }

	}


	private static void AccumulateMeshesInfo(IEnumerable<ProBuilderMesh> meshes, int offset, ref List<Vertex> vertices, ref List<Face> faces, ref List<Face> autoUvFaces, ref List<SharedVertex> sharedVertices, ref List<SharedVertex> sharedTextures, ref List<Material> materialMap, Transform targetTransform = null) { }

	[Obsolete("Combine(IEnumerable<ProBuilderMesh> meshes) is deprecated. Plase use Combine(IEnumerable<ProBuilderMesh> meshes, ProBuilderMesh meshTarget).")]
	public static List<ProBuilderMesh> Combine(IEnumerable<ProBuilderMesh> meshes) { }

	public static List<ProBuilderMesh> Combine(IEnumerable<ProBuilderMesh> meshes, ProBuilderMesh meshTarget) { }

	private static List<ProBuilderMesh> CombineToNewMeshes(IEnumerable<ProBuilderMesh> meshes) { }

	private static ProBuilderMesh CreateMeshFromSplit(List<Vertex> vertices, List<Face> faces, Dictionary<int, int> sharedVertexLookup, Dictionary<int, int> sharedTextureLookup, Dictionary<int, int> remap, Material[] materials) { }

	internal static List<ProBuilderMesh> SplitByMaxVertexCount(IList<Vertex> vertices, IList<Face> faces, IList<SharedVertex> sharedVertices, IList<SharedVertex> sharedTextures, uint maxVertexCount = null) { }

}

