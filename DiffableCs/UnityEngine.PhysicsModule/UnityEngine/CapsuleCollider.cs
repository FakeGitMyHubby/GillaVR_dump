namespace UnityEngine;

[NativeHeader("Modules/Physics/CapsuleCollider.h")]
[RequireComponent(typeof(Transform))]
public class CapsuleCollider : Collider
{

	public Vector3 center
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public int direction
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public float height
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float radius
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public CapsuleCollider() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(nint _unity_self, out Vector3 ret) { }

	public int get_direction() { }

	private static int get_direction_Injected(nint _unity_self) { }

	public float get_height() { }

	private static float get_height_Injected(nint _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(nint _unity_self) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(nint _unity_self, in Vector3 value) { }

	public void set_direction(int value) { }

	private static void set_direction_Injected(nint _unity_self, int value) { }

	public void set_height(float value) { }

	private static void set_height_Injected(nint _unity_self, float value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(nint _unity_self, float value) { }

}

