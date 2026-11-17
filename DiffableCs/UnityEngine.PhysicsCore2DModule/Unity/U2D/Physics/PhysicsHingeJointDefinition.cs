namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsHingeJointDefinition
{
	private PhysicsBody m_BodyA; //Field offset: 0x0
	private PhysicsBody m_BodyB; //Field offset: 0x8
	[SerializeField]
	private PhysicsTransform m_LocalAnchorA; //Field offset: 0x10
	[SerializeField]
	private PhysicsTransform m_LocalAnchorB; //Field offset: 0x20
	[SerializeField]
	private bool m_EnableUnpinned; //Field offset: 0x30
	[SerializeField]
	private bool m_EnableSpring; //Field offset: 0x31
	[SerializeField]
	private float m_SpringTargetAngle; //Field offset: 0x34
	[Min(0)]
	[SerializeField]
	private float m_SpringFrequency; //Field offset: 0x38
	[Min(0)]
	[SerializeField]
	private float m_SpringDamping; //Field offset: 0x3C
	[SerializeField]
	private bool m_EnableMotor; //Field offset: 0x40
	[SerializeField]
	private float m_MotorSpeed; //Field offset: 0x44
	[Min(0)]
	[SerializeField]
	private float m_MaxMotorTorque; //Field offset: 0x48
	[SerializeField]
	private bool m_EnableLimit; //Field offset: 0x4C
	[Range(-178, 178)]
	[SerializeField]
	private float m_LowerAngleLimit; //Field offset: 0x50
	[Range(-178, 178)]
	[SerializeField]
	private float m_UpperAngleLimit; //Field offset: 0x54
	[Min(0)]
	[SerializeField]
	private float m_ForceThreshold; //Field offset: 0x58
	[Min(0)]
	[SerializeField]
	private float m_TorqueThreshold; //Field offset: 0x5C
	[Range(0, 1000)]
	[SerializeField]
	private float m_TuningFrequency; //Field offset: 0x60
	[Range(0, 10)]
	[SerializeField]
	private float m_TuningDamping; //Field offset: 0x64
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawScale; //Field offset: 0x68
	[SerializeField]
	private bool m_WorldDrawing; //Field offset: 0x6C
	[SerializeField]
	private bool m_CollideConnected; //Field offset: 0x6D

	public static PhysicsHingeJointDefinition defaultDefinition
	{
		 get { } //Length: 128
	}

	public PhysicsHingeJointDefinition() { }

	public PhysicsHingeJointDefinition(bool useSettings) { }

	public static PhysicsHingeJointDefinition get_defaultDefinition() { }

}

