namespace UnityEngine;

[NativeHeader("Modules/Physics/MeshCollider.h")]
[NativeHeader("Runtime/Graphics/Mesh/Mesh.h")]
[RequireComponent(typeof(Transform))]
public class MeshCollider : Collider
{

	public bool convex
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Mesh sharedMesh
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public bool get_convex() { }

	private static bool get_convex_Injected(nint _unity_self) { }

	public Mesh get_sharedMesh() { }

	private static nint get_sharedMesh_Injected(nint _unity_self) { }

	public void set_convex(bool value) { }

	private static void set_convex_Injected(nint _unity_self, bool value) { }

	public void set_sharedMesh(Mesh value) { }

	private static void set_sharedMesh_Injected(nint _unity_self, nint value) { }

}

