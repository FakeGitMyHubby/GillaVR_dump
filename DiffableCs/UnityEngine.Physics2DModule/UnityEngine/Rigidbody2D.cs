namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Rigidbody2D.h")]
[RequireComponent(typeof(Transform))]
public sealed class Rigidbody2D : Component
{

	public float angularDamping
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[EditorBrowsable(1)]
	[ExcludeFromDocs]
	[Obsolete("angularDrag has been deprecated. Please use angularDamping. (UnityUpgradable) -> angularDamping", False)]
	public float angularDrag
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float angularVelocity
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public RigidbodyType2D bodyType
	{
		 get { } //Length: 120
		[NativeMethod("SetBodyType_Binding")]
		 set { } //Length: 128
	}

	public RigidbodyConstraints2D constraints
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[EditorBrowsable(1)]
	[ExcludeFromDocs]
	[Obsolete("drag has been deprecated. Please use linearDamping. (UnityUpgradable) -> linearDamping", False)]
	public float drag
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float inertia
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public RigidbodyInterpolation2D interpolation
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[EditorBrowsable(1)]
	[ExcludeFromDocs]
	[Obsolete("isKinematic has been deprecated. Please use bodyType.", False)]
	public bool isKinematic
	{
		 get { } //Length: 24
		 set { } //Length: 20
	}

	public float linearDamping
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public Vector2 linearVelocity
	{
		 get { } //Length: 136
		 set { } //Length: 132
	}

	public float mass
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public Vector2 position
	{
		 get { } //Length: 136
		 set { } //Length: 132
	}

	public float rotation
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[EditorBrowsable(1)]
	[ExcludeFromDocs]
	[Obsolete("velocity has been deprecated. Please use linearVelocity. (UnityUpgradable) -> linearVelocity", False)]
	public Vector2 velocity
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[ExcludeFromDocs]
	public void AddForce(Vector2 force) { }

	[NativeMethod("AddForce")]
	private void AddForce_Internal(Vector2 force, ForceMode2D mode) { }

	private static void AddForce_Internal_Injected(nint _unity_self, in Vector2 force, ForceMode2D mode) { }

	public void AddTorque(float torque, ForceMode2D mode) { }

	[ExcludeFromDocs]
	public void AddTorque(float torque) { }

	private static void AddTorque_Injected(nint _unity_self, float torque, ForceMode2D mode) { }

	public float get_angularDamping() { }

	private static float get_angularDamping_Injected(nint _unity_self) { }

	public float get_angularDrag() { }

	public float get_angularVelocity() { }

	private static float get_angularVelocity_Injected(nint _unity_self) { }

	public RigidbodyType2D get_bodyType() { }

	private static RigidbodyType2D get_bodyType_Injected(nint _unity_self) { }

	public RigidbodyConstraints2D get_constraints() { }

	private static RigidbodyConstraints2D get_constraints_Injected(nint _unity_self) { }

	public float get_drag() { }

	public float get_inertia() { }

	private static float get_inertia_Injected(nint _unity_self) { }

	public RigidbodyInterpolation2D get_interpolation() { }

	private static RigidbodyInterpolation2D get_interpolation_Injected(nint _unity_self) { }

	public bool get_isKinematic() { }

	public float get_linearDamping() { }

	private static float get_linearDamping_Injected(nint _unity_self) { }

	public Vector2 get_linearVelocity() { }

	private static void get_linearVelocity_Injected(nint _unity_self, out Vector2 ret) { }

	public float get_mass() { }

	private static float get_mass_Injected(nint _unity_self) { }

	public Vector2 get_position() { }

	private static void get_position_Injected(nint _unity_self, out Vector2 ret) { }

	public float get_rotation() { }

	private static float get_rotation_Injected(nint _unity_self) { }

	public Vector2 get_velocity() { }

	public bool IsSleeping() { }

	private static bool IsSleeping_Injected(nint _unity_self) { }

	public void set_angularDamping(float value) { }

	private static void set_angularDamping_Injected(nint _unity_self, float value) { }

	public void set_angularDrag(float value) { }

	public void set_angularVelocity(float value) { }

	private static void set_angularVelocity_Injected(nint _unity_self, float value) { }

	[NativeMethod("SetBodyType_Binding")]
	public void set_bodyType(RigidbodyType2D value) { }

	private static void set_bodyType_Injected(nint _unity_self, RigidbodyType2D value) { }

	public void set_constraints(RigidbodyConstraints2D value) { }

	private static void set_constraints_Injected(nint _unity_self, RigidbodyConstraints2D value) { }

	public void set_drag(float value) { }

	public void set_inertia(float value) { }

	private static void set_inertia_Injected(nint _unity_self, float value) { }

	public void set_interpolation(RigidbodyInterpolation2D value) { }

	private static void set_interpolation_Injected(nint _unity_self, RigidbodyInterpolation2D value) { }

	public void set_isKinematic(bool value) { }

	public void set_linearDamping(float value) { }

	private static void set_linearDamping_Injected(nint _unity_self, float value) { }

	public void set_linearVelocity(Vector2 value) { }

	private static void set_linearVelocity_Injected(nint _unity_self, in Vector2 value) { }

	public void set_mass(float value) { }

	private static void set_mass_Injected(nint _unity_self, float value) { }

	public void set_position(Vector2 value) { }

	private static void set_position_Injected(nint _unity_self, in Vector2 value) { }

	public void set_rotation(float value) { }

	private static void set_rotation_Injected(nint _unity_self, float value) { }

	public void set_velocity(Vector2 value) { }

	public void Sleep() { }

	private static void Sleep_Injected(nint _unity_self) { }

	[NativeMethod("Wake")]
	public void WakeUp() { }

	private static void WakeUp_Injected(nint _unity_self) { }

}

