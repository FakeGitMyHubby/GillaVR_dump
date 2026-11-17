namespace UnityEngine;

[NativeHeader("Modules/Physics/BoxCollider.h")]
[RequireComponent(typeof(Transform))]
public class BoxCollider : Collider
{

	public Vector3 center
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public Vector3 size
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public BoxCollider() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(nint _unity_self, out Vector3 ret) { }

	public Vector3 get_size() { }

	private static void get_size_Injected(nint _unity_self, out Vector3 ret) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(nint _unity_self, in Vector3 value) { }

	public void set_size(Vector3 value) { }

	private static void set_size_Injected(nint _unity_self, in Vector3 value) { }

}

