namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsRelativeJointDefinition
{
	private PhysicsBody m_BodyA; //Field offset: 0x0
	private PhysicsBody m_BodyB; //Field offset: 0x8
	[SerializeField]
	private PhysicsTransform m_LocalAnchorA; //Field offset: 0x10
	[SerializeField]
	private PhysicsTransform m_LocalAnchorB; //Field offset: 0x20
	[SerializeField]
	private Vector2 m_LinearVelocity; //Field offset: 0x30
	[SerializeField]
	private float m_AngularVelocity; //Field offset: 0x38
	[Min(0)]
	[SerializeField]
	private float m_MaxForce; //Field offset: 0x3C
	[Min(0)]
	[SerializeField]
	private float m_MaxTorque; //Field offset: 0x40
	[Min(0)]
	[SerializeField]
	private float m_SpringLinearFrequency; //Field offset: 0x44
	[Min(0)]
	[SerializeField]
	private float m_SpringAngularFrequency; //Field offset: 0x48
	[Min(0)]
	[SerializeField]
	private float m_SpringLinearDamping; //Field offset: 0x4C
	[Min(0)]
	[SerializeField]
	private float m_SpringAngularDamping; //Field offset: 0x50
	[Min(0)]
	[SerializeField]
	private float m_SpringMaxForce; //Field offset: 0x54
	[Min(0)]
	[SerializeField]
	private float m_SpringMaxTorque; //Field offset: 0x58
	[Min(0)]
	[SerializeField]
	private float m_ForceThreshold; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float m_TorqueThreshold; //Field offset: 0x60
	[Range(0, 1000)]
	[SerializeField]
	private float m_TuningFrequency; //Field offset: 0x64
	[Range(0, 10)]
	[SerializeField]
	private float m_TuningDamping; //Field offset: 0x68
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawScale; //Field offset: 0x6C
	[SerializeField]
	private bool m_WorldDrawing; //Field offset: 0x70
	[SerializeField]
	private bool m_CollideConnected; //Field offset: 0x71

	public static PhysicsRelativeJointDefinition defaultDefinition
	{
		 get { } //Length: 136
	}

	public PhysicsRelativeJointDefinition() { }

	public PhysicsRelativeJointDefinition(bool useSettings) { }

	public static PhysicsRelativeJointDefinition get_defaultDefinition() { }

}

