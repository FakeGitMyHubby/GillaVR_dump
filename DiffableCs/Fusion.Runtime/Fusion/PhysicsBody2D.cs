namespace Fusion;

public class PhysicsBody2D : AbstractPhysicsBody
{
	private readonly Rigidbody2D _rb; //Field offset: 0x18

	public override float AngularDrag
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override Vector3 AngularVelocity
	{
		 get { } //Length: 132
		 set { } //Length: 28
	}

	public override Component Component
	{
		 get { } //Length: 8
	}

	public override float Drag
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override int EncodedConstraints
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override NetworkRigidbodyFlags Flags
	{
		 get { } //Length: 88
	}

	public override Vector3 Gravity
	{
		 get { } //Length: 88
	}

	public float Inertia2D
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override Vector3 InertiaTensor
	{
		 get { } //Length: 132
		 set { } //Length: 28
	}

	public override BodyInterpolation Interpolation
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override bool Kinematic
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public override Vector3 LinearVelocity
	{
		 get { } //Length: 36
		 set { } //Length: 24
	}

	public override float Mass
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override Vector3 Position
	{
		 get { } //Length: 36
		 set { } //Length: 24
	}

	public Rigidbody2D Rigidbody2D
	{
		 get { } //Length: 8
	}

	public override Quaternion Rotation
	{
		 get { } //Length: 172
		 set { } //Length: 96
	}

	public override bool Sleeping
	{
		 get { } //Length: 24
		 set { } //Length: 48
	}

	public override Transform Transform
	{
		 get { } //Length: 24
	}

	public override bool Valid
	{
		 get { } //Length: 92
	}

	public PhysicsBody2D(Rigidbody2D rb) { }

	public override void AddForce(Vector3 force) { }

	public override void AddTorque(Vector3 torque) { }

	public override float get_AngularDrag() { }

	public override Vector3 get_AngularVelocity() { }

	public override Component get_Component() { }

	public override float get_Drag() { }

	public override int get_EncodedConstraints() { }

	public override NetworkRigidbodyFlags get_Flags() { }

	public override Vector3 get_Gravity() { }

	public float get_Inertia2D() { }

	public override Vector3 get_InertiaTensor() { }

	public override BodyInterpolation get_Interpolation() { }

	public override bool get_Kinematic() { }

	public override Vector3 get_LinearVelocity() { }

	public override float get_Mass() { }

	public override Vector3 get_Position() { }

	public Rigidbody2D get_Rigidbody2D() { }

	public override Quaternion get_Rotation() { }

	public override bool get_Sleeping() { }

	public override Transform get_Transform() { }

	public override bool get_Valid() { }

	public override void set_AngularDrag(float value) { }

	public override void set_AngularVelocity(Vector3 value) { }

	public override void set_Drag(float value) { }

	public override void set_EncodedConstraints(int value) { }

	public void set_Inertia2D(float value) { }

	public override void set_InertiaTensor(Vector3 value) { }

	public override void set_Interpolation(BodyInterpolation value) { }

	public override void set_Kinematic(bool value) { }

	public override void set_LinearVelocity(Vector3 value) { }

	public override void set_Mass(float value) { }

	public override void set_Position(Vector3 value) { }

	public override void set_Rotation(Quaternion value) { }

	public override void set_Sleeping(bool value) { }

}

