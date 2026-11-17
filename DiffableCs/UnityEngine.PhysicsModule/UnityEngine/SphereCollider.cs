namespace UnityEngine;

[NativeHeader("Modules/Physics/SphereCollider.h")]
[RequireComponent(typeof(Transform))]
public class SphereCollider : Collider
{

	public Vector3 center
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public float radius
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public SphereCollider() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(nint _unity_self, out Vector3 ret) { }

	public float get_radius() { }

	private static float get_radius_Injected(nint _unity_self) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(nint _unity_self, in Vector3 value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(nint _unity_self, float value) { }

}

