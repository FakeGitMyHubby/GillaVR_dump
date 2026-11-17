namespace UnityEngine.ProBuilder;

internal sealed class FaceRebuildData
{
	public Face face; //Field offset: 0x10
	public List<Vertex> vertices; //Field offset: 0x18
	public List<int> sharedIndexes; //Field offset: 0x20
	public List<int> sharedIndexesUV; //Field offset: 0x28
	private int _appliedOffset; //Field offset: 0x30

	public FaceRebuildData() { }

	public static void Apply(IEnumerable<FaceRebuildData> newFaces, ProBuilderMesh mesh, List<Vertex> vertices = null, List<Face> faces = null) { }

	public static void Apply(IEnumerable<FaceRebuildData> newFaces, List<Vertex> vertices, List<Face> faces, Dictionary<int, int> sharedVertexLookup, Dictionary<int, int> sharedTextureLookup = null) { }

	public int Offset() { }

	public override string ToString() { }

}

