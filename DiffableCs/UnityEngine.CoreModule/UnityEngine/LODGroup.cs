namespace UnityEngine;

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

	public LOD[] GetLODs() { }

	private static LOD[] GetLODs_Injected(nint _unity_self) { }

}

