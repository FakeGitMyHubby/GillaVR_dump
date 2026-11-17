namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsDistanceJointDefinition
{
	private PhysicsBody m_BodyA; //Field offset: 0x0
	private PhysicsBody m_BodyB; //Field offset: 0x8
	[SerializeField]
	private PhysicsTransform m_LocalAnchorA; //Field offset: 0x10
	[SerializeField]
	private PhysicsTransform m_LocalAnchorB; //Field offset: 0x20
	[Min(1E-45)]
	[SerializeField]
	private float m_Distance; //Field offset: 0x30
	[SerializeField]
	private bool m_EnableSpring; //Field offset: 0x34
	[Min(0)]
	[SerializeField]
	private float m_SpringFrequency; //Field offset: 0x38
	[Min(0)]
	[SerializeField]
	private float m_SpringDamping; //Field offset: 0x3C
	[SerializeField]
	private float m_SpringLowerForce; //Field offset: 0x40
	[SerializeField]
	private float m_SpringUpperForce; //Field offset: 0x44
	[SerializeField]
	private bool m_EnableMotor; //Field offset: 0x48
	[SerializeField]
	private float m_MotorSpeed; //Field offset: 0x4C
	[SerializeField]
	private float m_MaxMotorForce; //Field offset: 0x50
	[SerializeField]
	private bool m_EnableLimit; //Field offset: 0x54
	[Min(0)]
	[SerializeField]
	private float m_MinDistanceLimit; //Field offset: 0x58
	[Min(0)]
	[SerializeField]
	private float m_MaxDistanceLimit; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float m_ForceThreshold; //Field offset: 0x60
	[Min(0)]
	[SerializeField]
	private float m_TorqueThreshold; //Field offset: 0x64
	[Range(0, 1000)]
	[SerializeField]
	private float m_TuningFrequency; //Field offset: 0x68
	[Range(0, 10)]
	[SerializeField]
	private float m_TuningDamping; //Field offset: 0x6C
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawScale; //Field offset: 0x70
	[SerializeField]
	private bool m_WorldDrawing; //Field offset: 0x74
	[SerializeField]
	private bool m_CollideConnected; //Field offset: 0x75

	public static PhysicsDistanceJointDefinition defaultDefinition
	{
		 get { } //Length: 136
	}

	public PhysicsDistanceJointDefinition() { }

	public PhysicsDistanceJointDefinition(bool useSettings) { }

	public static PhysicsDistanceJointDefinition get_defaultDefinition() { }

}

