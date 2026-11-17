namespace UnityEngine.ProBuilder.MeshOperations;

public sealed class MeshImporter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public HashSet<Face> remove; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal bool <MergePairs>b__0(Face x) { }

	}

	private static readonly MeshImportSettings k_DefaultImportSettings; //Field offset: 0x0
	private Mesh m_SourceMesh; //Field offset: 0x10
	private Material[] m_SourceMaterials; //Field offset: 0x18
	private ProBuilderMesh m_Destination; //Field offset: 0x20
	private Vertex[] m_Vertices; //Field offset: 0x28

	private static MeshImporter() { }

	public MeshImporter(GameObject gameObject) { }

	public MeshImporter(Mesh sourceMesh, Material[] sourceMaterials, ProBuilderMesh destination) { }

	[EditorBrowsable(1)]
	[Obsolete]
	public MeshImporter(ProBuilderMesh destination) { }

	[EditorBrowsable(1)]
	[Obsolete]
	public bool Import(GameObject go, MeshImportSettings importSettings = null) { }

	public void Import(MeshImportSettings importSettings = null) { }

}

