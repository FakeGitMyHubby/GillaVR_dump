namespace Fusion;

public abstract class AbstractPhysicsBody
{
	public delegate CustomErrorDetectionDelegate
	{

		public CustomErrorDetectionDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkTransform networkTransform, float physicsDt, AbstractPhysicsBody physicsBody, Vector3 previousLocalPosition, Vector3 previousExtrapolatedPosition, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot extrapolatedSnapshot, AsyncCallback callback, object object) { }

		public virtual float EndInvoke(ref KinematicSnapshot localSnapshot, ref KinematicSnapshot extrapolatedSnapshot, IAsyncResult result) { }

		public virtual float Invoke(NetworkTransform networkTransform, float physicsDt, AbstractPhysicsBody physicsBody, Vector3 previousLocalPosition, Vector3 previousExtrapolatedPosition, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot extrapolatedSnapshot) { }

	}

	public bool WasColliding; //Field offset: 0x10

	public abstract float AngularDrag
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract Vector3 AngularVelocity
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract Component Component
	{
		 get { } //Length: 0
	}

	public abstract float Drag
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract int EncodedConstraints
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract NetworkRigidbodyFlags Flags
	{
		 get { } //Length: 0
	}

	public abstract Vector3 Gravity
	{
		 get { } //Length: 0
	}

	public abstract Vector3 InertiaTensor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract BodyInterpolation Interpolation
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract bool Kinematic
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract Vector3 LinearVelocity
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract float Mass
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract Vector3 Position
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract Quaternion Rotation
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract bool Sleeping
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract Transform Transform
	{
		 get { } //Length: 0
	}

	public abstract bool Valid
	{
		 get { } //Length: 0
	}

	protected AbstractPhysicsBody() { }

	public abstract void AddForce(Vector3 force) { }

	public abstract void AddTorque(Vector3 torque) { }

	public abstract float get_AngularDrag() { }

	public abstract Vector3 get_AngularVelocity() { }

	public abstract Component get_Component() { }

	public abstract float get_Drag() { }

	public abstract int get_EncodedConstraints() { }

	public abstract NetworkRigidbodyFlags get_Flags() { }

	public abstract Vector3 get_Gravity() { }

	public abstract Vector3 get_InertiaTensor() { }

	public abstract BodyInterpolation get_Interpolation() { }

	public abstract bool get_Kinematic() { }

	public abstract Vector3 get_LinearVelocity() { }

	public abstract float get_Mass() { }

	public abstract Vector3 get_Position() { }

	public abstract Quaternion get_Rotation() { }

	public abstract bool get_Sleeping() { }

	public abstract Transform get_Transform() { }

	public abstract bool get_Valid() { }

	public abstract void set_AngularDrag(float value) { }

	public abstract void set_AngularVelocity(Vector3 value) { }

	public abstract void set_Drag(float value) { }

	public abstract void set_EncodedConstraints(int value) { }

	public abstract void set_InertiaTensor(Vector3 value) { }

	public abstract void set_Interpolation(BodyInterpolation value) { }

	public abstract void set_Kinematic(bool value) { }

	public abstract void set_LinearVelocity(Vector3 value) { }

	public abstract void set_Mass(float value) { }

	public abstract void set_Position(Vector3 value) { }

	public abstract void set_Rotation(Quaternion value) { }

	public abstract void set_Sleeping(bool value) { }

}

