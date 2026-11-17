namespace UnityEngine.AI;

[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
public sealed class NavMeshData : Object
{

	public NavMeshData() { }

	[StaticAccessor("NavMeshDataBindings", 2)]
	private static void Internal_Create(NavMeshData mono, int agentTypeID) { }

}

