namespace UnityEngine.ProBuilder;

public sealed class Submesh
{
	[SerializeField]
	internal int[] m_Indexes; //Field offset: 0x10
	[SerializeField]
	internal MeshTopology m_Topology; //Field offset: 0x18
	[SerializeField]
	internal int m_SubmeshIndex; //Field offset: 0x1C

	public IEnumerable<int> indexes
	{
		 get { } //Length: 124
		 set { } //Length: 100
	}

	public int submeshIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MeshTopology topology
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Submesh(int submeshIndex, MeshTopology topology, IEnumerable<int> indexes) { }

	public Submesh(Mesh mesh, int subMeshIndex) { }

	public IEnumerable<int> get_indexes() { }

	public int get_submeshIndex() { }

	public MeshTopology get_topology() { }

	internal static int GetSubmeshCount(ProBuilderMesh mesh) { }

	public static Submesh[] GetSubmeshes(IEnumerable<Face> faces, int submeshCount, MeshTopology preferredTopology = null) { }

	internal static void MapFaceMaterialsToSubmeshIndex(ProBuilderMesh mesh) { }

	public void set_indexes(IEnumerable<int> value) { }

	public void set_submeshIndex(int value) { }

	public void set_topology(MeshTopology value) { }

	public override string ToString() { }

}

