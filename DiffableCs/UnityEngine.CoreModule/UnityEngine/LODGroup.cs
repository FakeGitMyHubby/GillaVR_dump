namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LOD/LODGroupManager.h")]
[NativeHeader("Runtime/Graphics/LOD/LODGroup.h")]
[NativeHeader("Runtime/Graphics/LOD/LODUtility.h")]
[StaticAccessor("GetLODGroupManager()", 0)]
public class LODGroup : Component
{

	public Vector3 localReferencePoint
	{
		 get { } //Length: 152
	}

	public float size
	{
		 get { } //Length: 120
	}

	public Vector3 get_localReferencePoint() { }

	private static void get_localReferencePoint_Injected(nint _unity_self, out Vector3 ret) { }

	public float get_size() { }

	private static float get_size_Injected(nint _unity_self) { }

	[FreeFunction("GetLODs_Binding", HasExplicitThis = True)]
	public LOD[] GetLODs() { }

	private static LOD[] GetLODs_Injected(nint _unity_self) { }

}

