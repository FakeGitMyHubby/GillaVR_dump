namespace UnityEngine;

[NativeHeader("Modules/Physics/Rigidbody.h")]
[RequireComponent(typeof(Transform))]
public class Rigidbody : Component
{

	public float angularDamping
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[EditorBrowsable(1)]
	[Obsolete("Please use Rigidbody.angularDamping instead. (UnityUpgradable) -> angularDamping")]
	public float angularDrag
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Vector3 angularVelocity
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public Vector3 centerOfMass
	{
		 set { } //Length: 144
	}

	public CollisionDetectionMode collisionDetectionMode
	{
		 set { } //Length: 128
	}

	public RigidbodyConstraints constraints
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[EditorBrowsable(1)]
	[Obsolete("Please use Rigidbody.linearDamping instead. (UnityUpgradable) -> linearDamping")]
	public float drag
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public LayerMask excludeLayers
	{
		 set { } //Length: 132
	}

	public Vector3 inertiaTensor
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public RigidbodyInterpolation interpolation
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool isKinematic
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public float linearDamping
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public Vector3 linearVelocity
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public float mass
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float maxAngularVelocity
	{
		 set { } //Length: 136
	}

	public float maxDepenetrationVelocity
	{
		 set { } //Length: 136
	}

	public Vector3 position
	{
		 get { } //Length: 152
		 set { } //Length: 144
	}

	public Quaternion rotation
	{
		 get { } //Length: 148
		 set { } //Length: 144
	}

	public float sleepThreshold
	{
		 set { } //Length: 136
	}

	public int solverIterations
	{
		 set { } //Length: 128
	}

	public int solverVelocityIterations
	{
		 set { } //Length: 128
	}

	public bool useGravity
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	[EditorBrowsable(1)]
	[Obsolete("Please use Rigidbody.linearVelocity instead. (UnityUpgradable) -> linearVelocity")]
	public Vector3 velocity
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public Vector3 worldCenterOfMass
	{
		 get { } //Length: 152
	}

	public Rigidbody() { }

	[ExcludeFromDocs]
	public void AddForce(Vector3 force) { }

	public void AddForce(Vector3 force, ForceMode mode) { }

	private static void AddForce_Injected(nint _unity_self, in Vector3 force, ForceMode mode) { }

	public void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode) { }

	private static void AddForceAtPosition_Injected(nint _unity_self, in Vector3 force, in Vector3 position, ForceMode mode) { }

	[ExcludeFromDocs]
	public void AddTorque(Vector3 torque) { }

	public void AddTorque(Vector3 torque, ForceMode mode) { }

	private static void AddTorque_Injected(nint _unity_self, in Vector3 torque, ForceMode mode) { }

	public float get_angularDamping() { }

	private static float get_angularDamping_Injected(nint _unity_self) { }

	public float get_angularDrag() { }

	public Vector3 get_angularVelocity() { }

	private static void get_angularVelocity_Injected(nint _unity_self, out Vector3 ret) { }

	public RigidbodyConstraints get_constraints() { }

	private static RigidbodyConstraints get_constraints_Injected(nint _unity_self) { }

	public float get_drag() { }

	public Vector3 get_inertiaTensor() { }

	private static void get_inertiaTensor_Injected(nint _unity_self, out Vector3 ret) { }

	public RigidbodyInterpolation get_interpolation() { }

	private static RigidbodyInterpolation get_interpolation_Injected(nint _unity_self) { }

	public bool get_isKinematic() { }

	private static bool get_isKinematic_Injected(nint _unity_self) { }

	public float get_linearDamping() { }

	private static float get_linearDamping_Injected(nint _unity_self) { }

	public Vector3 get_linearVelocity() { }

	private static void get_linearVelocity_Injected(nint _unity_self, out Vector3 ret) { }

	public float get_mass() { }

	private static float get_mass_Injected(nint _unity_self) { }

	public Vector3 get_position() { }

	private static void get_position_Injected(nint _unity_self, out Vector3 ret) { }

	public Quaternion get_rotation() { }

	private static void get_rotation_Injected(nint _unity_self, out Quaternion ret) { }

	public bool get_useGravity() { }

	private static bool get_useGravity_Injected(nint _unity_self) { }

	public Vector3 get_velocity() { }

	public Vector3 get_worldCenterOfMass() { }

	private static void get_worldCenterOfMass_Injected(nint _unity_self, out Vector3 ret) { }

	public Vector3 GetPointVelocity(Vector3 worldPoint) { }

	private static void GetPointVelocity_Injected(nint _unity_self, in Vector3 worldPoint, out Vector3 ret) { }

	public bool IsSleeping() { }

	private static bool IsSleeping_Injected(nint _unity_self) { }

	public void MovePosition(Vector3 position) { }

	private static void MovePosition_Injected(nint _unity_self, in Vector3 position) { }

	public void MoveRotation(Quaternion rotation) { }

	private static void MoveRotation_Injected(nint _unity_self, in Quaternion rotation) { }

	public void set_angularDamping(float value) { }

	private static void set_angularDamping_Injected(nint _unity_self, float value) { }

	public void set_angularDrag(float value) { }

	public void set_angularVelocity(Vector3 value) { }

	private static void set_angularVelocity_Injected(nint _unity_self, in Vector3 value) { }

	public void set_centerOfMass(Vector3 value) { }

	private static void set_centerOfMass_Injected(nint _unity_self, in Vector3 value) { }

	public void set_collisionDetectionMode(CollisionDetectionMode value) { }

	private static void set_collisionDetectionMode_Injected(nint _unity_self, CollisionDetectionMode value) { }

	public void set_constraints(RigidbodyConstraints value) { }

	private static void set_constraints_Injected(nint _unity_self, RigidbodyConstraints value) { }

	public void set_drag(float value) { }

	public void set_excludeLayers(LayerMask value) { }

	private static void set_excludeLayers_Injected(nint _unity_self, in LayerMask value) { }

	public void set_inertiaTensor(Vector3 value) { }

	private static void set_inertiaTensor_Injected(nint _unity_self, in Vector3 value) { }

	public void set_interpolation(RigidbodyInterpolation value) { }

	private static void set_interpolation_Injected(nint _unity_self, RigidbodyInterpolation value) { }

	public void set_isKinematic(bool value) { }

	private static void set_isKinematic_Injected(nint _unity_self, bool value) { }

	public void set_linearDamping(float value) { }

	private static void set_linearDamping_Injected(nint _unity_self, float value) { }

	public void set_linearVelocity(Vector3 value) { }

	private static void set_linearVelocity_Injected(nint _unity_self, in Vector3 value) { }

	public void set_mass(float value) { }

	private static void set_mass_Injected(nint _unity_self, float value) { }

	public void set_maxAngularVelocity(float value) { }

	private static void set_maxAngularVelocity_Injected(nint _unity_self, float value) { }

	public void set_maxDepenetrationVelocity(float value) { }

	private static void set_maxDepenetrationVelocity_Injected(nint _unity_self, float value) { }

	public void set_position(Vector3 value) { }

	private static void set_position_Injected(nint _unity_self, in Vector3 value) { }

	public void set_rotation(Quaternion value) { }

	private static void set_rotation_Injected(nint _unity_self, in Quaternion value) { }

	public void set_sleepThreshold(float value) { }

	private static void set_sleepThreshold_Injected(nint _unity_self, float value) { }

	public void set_solverIterations(int value) { }

	private static void set_solverIterations_Injected(nint _unity_self, int value) { }

	public void set_solverVelocityIterations(int value) { }

	private static void set_solverVelocityIterations_Injected(nint _unity_self, int value) { }

	public void set_useGravity(bool value) { }

	private static void set_useGravity_Injected(nint _unity_self, bool value) { }

	public void set_velocity(Vector3 value) { }

	public void Sleep() { }

	private static void Sleep_Injected(nint _unity_self) { }

	public void WakeUp() { }

	private static void WakeUp_Injected(nint _unity_self) { }

}

