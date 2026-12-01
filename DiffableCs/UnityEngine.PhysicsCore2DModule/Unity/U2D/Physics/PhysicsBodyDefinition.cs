namespace Unity.U2D.Physics;

public struct PhysicsBodyDefinition
{
	private BodyType m_BodyType; //Field offset: 0x0
	private BodyConstraints m_BodyConstraints; //Field offset: 0x4
	private TransformWriteMode m_TransformWriteMode; //Field offset: 0x8
	private Vector2 m_Position; //Field offset: 0xC
	private PhysicsRotate m_Rotation; //Field offset: 0x14
	private Vector2 m_LinearVelocity; //Field offset: 0x1C
	private float m_AngularVelocity; //Field offset: 0x24
	private float m_LinearDamping; //Field offset: 0x28
	private float m_AngularDamping; //Field offset: 0x2C
	private float m_GravityScale; //Field offset: 0x30
	private float m_SleepThreshold; //Field offset: 0x34
	private float m_CollisionThreshold; //Field offset: 0x38
	private bool m_FastCollisionsAllowed; //Field offset: 0x3C
	private bool m_FastRotationAllowed; //Field offset: 0x3D
	private bool m_ContactRecyclingAllowed; //Field offset: 0x3E
	private bool m_SleepingAllowed; //Field offset: 0x3F
	private bool m_Awake; //Field offset: 0x40
	private bool m_Enabled; //Field offset: 0x41
	private bool m_WorldDrawing; //Field offset: 0x42

	public static PhysicsBodyDefinition defaultDefinition
	{
		 get { } //Length: 124
	}

	public PhysicsBodyDefinition() { }

	public PhysicsBodyDefinition(bool useSettings) { }

	public static PhysicsBodyDefinition get_defaultDefinition() { }

}

