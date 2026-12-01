namespace Unity.U2D.Physics;

public struct PhysicsRotate : PlayFabRequestEvent<GetStoreItemsRequest>
{
	private static readonly PhysicsRotate identityRotation; //Field offset: 0x0
	private static readonly PhysicsRotate leftRotation; //Field offset: 0x8
	private static readonly PhysicsRotate upRotation; //Field offset: 0x10
	private static readonly PhysicsRotate downRotation; //Field offset: 0x18
	public Vector2 direction; //Field offset: 0x0

	public float cos
	{
		 get { } //Length: 8
	}

	public float degrees
	{
		 get { } //Length: 132
	}

	public static PhysicsRotate identity
	{
		 get { } //Length: 88
	}

	public bool isValid
	{
		 get { } //Length: 72
	}

	public float radians
	{
		 get { } //Length: 68
	}

	public float sin
	{
		 get { } //Length: 8
	}

	private static PhysicsRotate() { }

	public PhysicsRotate() { }

	public PhysicsRotate(Vector2 direction) { }

	public static PhysicsRotate FromRadians(float radians) { }

	public float get_cos() { }

	public float get_degrees() { }

	public static PhysicsRotate get_identity() { }

	public bool get_isValid() { }

	public float get_radians() { }

	public float get_sin() { }

	public PhysicsRotate IntegrateRotation(float deltaAngle) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public override string ToString() { }

}

