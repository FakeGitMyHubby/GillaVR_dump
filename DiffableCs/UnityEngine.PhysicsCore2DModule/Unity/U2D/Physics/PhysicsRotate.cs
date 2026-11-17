namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsRotate : T
{
	private static readonly PhysicsRotate identityRotation; //Field offset: 0x0
	private static readonly PhysicsRotate leftRotation; //Field offset: 0x8
	private static readonly PhysicsRotate upRotation; //Field offset: 0x10
	private static readonly PhysicsRotate downRotation; //Field offset: 0x18
	public Vector2 direction; //Field offset: 0x0

	public float cos
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public float degrees
	{
		[IsReadOnly]
		 get { } //Length: 132
	}

	public static PhysicsRotate identity
	{
		 get { } //Length: 88
	}

	public bool isValid
	{
		[IsReadOnly]
		 get { } //Length: 72
	}

	public float radians
	{
		[IsReadOnly]
		 get { } //Length: 68
	}

	public float sin
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	private static PhysicsRotate() { }

	public PhysicsRotate() { }

	public PhysicsRotate(Vector2 direction) { }

	public static PhysicsRotate FromRadians(float radians) { }

	[IsReadOnly]
	public float get_cos() { }

	[IsReadOnly]
	public float get_degrees() { }

	public static PhysicsRotate get_identity() { }

	[IsReadOnly]
	public bool get_isValid() { }

	[IsReadOnly]
	public float get_radians() { }

	[IsReadOnly]
	public float get_sin() { }

	[IsReadOnly]
	public PhysicsRotate IntegrateRotation(float deltaAngle) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	[IsReadOnly]
	public override string ToString() { }

}

