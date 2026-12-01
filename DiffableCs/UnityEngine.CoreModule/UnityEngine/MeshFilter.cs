namespace UnityEngine;

public sealed class MeshFilter : Component
{

	public Mesh mesh
	{
		 set { } //Length: 180
	}

	public Mesh sharedMesh
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public MeshFilter() { }

	private void DontStripMeshFilter() { }

	public Mesh get_sharedMesh() { }

	private static nint get_sharedMesh_Injected(nint _unity_self) { }

	public void set_mesh(Mesh value) { }

	private static void set_mesh_Injected(nint _unity_self, nint value) { }

	public void set_sharedMesh(Mesh value) { }

	private static void set_sharedMesh_Injected(nint _unity_self, nint value) { }

}

