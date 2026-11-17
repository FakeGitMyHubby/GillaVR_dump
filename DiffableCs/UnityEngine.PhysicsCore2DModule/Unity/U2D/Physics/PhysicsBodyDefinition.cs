namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsBodyDefinition
{
	[SerializeField]
	private BodyType m_BodyType; //Field offset: 0x0
	[SerializeField]
	private BodyConstraints m_BodyConstraints; //Field offset: 0x4
	[SerializeField]
	private TransformWriteMode m_TransformWriteMode; //Field offset: 0x8
	[SerializeField]
	private Vector2 m_Position; //Field offset: 0xC
	[SerializeField]
	private PhysicsRotate m_Rotation; //Field offset: 0x14
	[SerializeField]
	private Vector2 m_LinearVelocity; //Field offset: 0x1C
	[SerializeField]
	private float m_AngularVelocity; //Field offset: 0x24
	[Min(0)]
	[SerializeField]
	private float m_LinearDamping; //Field offset: 0x28
	[Min(0)]
	[SerializeField]
	private float m_AngularDamping; //Field offset: 0x2C
	[SerializeField]
	private float m_GravityScale; //Field offset: 0x30
	[Min(0)]
	[SerializeField]
	private float m_SleepThreshold; //Field offset: 0x34
	[Range(0, 1)]
	[SerializeField]
	private float m_CollisionThreshold; //Field offset: 0x38
	[SerializeField]
	private bool m_FastCollisionsAllowed; //Field offset: 0x3C
	[SerializeField]
	private bool m_FastRotationAllowed; //Field offset: 0x3D
	[SerializeField]
	private bool m_ContactRecyclingAllowed; //Field offset: 0x3E
	[SerializeField]
	private bool m_SleepingAllowed; //Field offset: 0x3F
	[SerializeField]
	private bool m_Awake; //Field offset: 0x40
	[SerializeField]
	private bool m_Enabled; //Field offset: 0x41
	[SerializeField]
	private bool m_WorldDrawing; //Field offset: 0x42

	public static PhysicsBodyDefinition defaultDefinition
	{
		 get { } //Length: 124
	}

	public PhysicsBodyDefinition() { }

	public PhysicsBodyDefinition(bool useSettings) { }

	public static PhysicsBodyDefinition get_defaultDefinition() { }

}

