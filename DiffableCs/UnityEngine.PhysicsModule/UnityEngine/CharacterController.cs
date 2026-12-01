namespace UnityEngine;

public class CharacterController : Collider
{

	public Vector3 center
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public CollisionFlags collisionFlags
	{
		 get { } //Length: 120
	}

	public float height
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public bool isGrounded
	{
		 get { } //Length: 120
	}

	public float radius
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float skinWidth
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float slopeLimit
	{
		 set { } //Length: 136
	}

	public float stepOffset
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public Vector3 velocity
	{
		 get { } //Length: 152
	}

	public CharacterController() { }

	public Vector3 get_center() { }

	private static void get_center_Injected(nint _unity_self, out Vector3 ret) { }

	public CollisionFlags get_collisionFlags() { }

	private static CollisionFlags get_collisionFlags_Injected(nint _unity_self) { }

	public float get_height() { }

	private static float get_height_Injected(nint _unity_self) { }

	public bool get_isGrounded() { }

	private static bool get_isGrounded_Injected(nint _unity_self) { }

	public float get_radius() { }

	private static float get_radius_Injected(nint _unity_self) { }

	public float get_skinWidth() { }

	private static float get_skinWidth_Injected(nint _unity_self) { }

	public float get_stepOffset() { }

	private static float get_stepOffset_Injected(nint _unity_self) { }

	public Vector3 get_velocity() { }

	private static void get_velocity_Injected(nint _unity_self, out Vector3 ret) { }

	public CollisionFlags Move(Vector3 motion) { }

	private static CollisionFlags Move_Injected(nint _unity_self, in Vector3 motion) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(nint _unity_self, in Vector3 value) { }

	public void set_height(float value) { }

	private static void set_height_Injected(nint _unity_self, float value) { }

	public void set_radius(float value) { }

	private static void set_radius_Injected(nint _unity_self, float value) { }

	public void set_skinWidth(float value) { }

	private static void set_skinWidth_Injected(nint _unity_self, float value) { }

	public void set_slopeLimit(float value) { }

	private static void set_slopeLimit_Injected(nint _unity_self, float value) { }

	public void set_stepOffset(float value) { }

	private static void set_stepOffset_Injected(nint _unity_self, float value) { }

}

