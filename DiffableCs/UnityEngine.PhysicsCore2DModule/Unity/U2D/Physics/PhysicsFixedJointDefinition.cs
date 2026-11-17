namespace Unity.U2D.Physics;

[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsFixedJointDefinition
{
	private PhysicsBody m_BodyA; //Field offset: 0x0
	private PhysicsBody m_BodyB; //Field offset: 0x8
	[SerializeField]
	private PhysicsTransform m_LocalAnchorA; //Field offset: 0x10
	[SerializeField]
	private PhysicsTransform m_LocalAnchorB; //Field offset: 0x20
	[Min(0)]
	[SerializeField]
	private float m_LinearFrequency; //Field offset: 0x30
	[Min(0)]
	[SerializeField]
	private float m_LinearDamping; //Field offset: 0x34
	[Min(0)]
	[SerializeField]
	private float m_AngularFrequency; //Field offset: 0x38
	[Min(0)]
	[SerializeField]
	private float m_AngularDamping; //Field offset: 0x3C
	[Min(0)]
	[SerializeField]
	private float m_ForceThreshold; //Field offset: 0x40
	[Min(0)]
	[SerializeField]
	private float m_TorqueThreshold; //Field offset: 0x44
	[Range(0, 1000)]
	[SerializeField]
	private float m_TuningFrequency; //Field offset: 0x48
	[Range(0, 10)]
	[SerializeField]
	private float m_TuningDamping; //Field offset: 0x4C
	[Range(0.0001, 10)]
	[SerializeField]
	private float m_DrawScale; //Field offset: 0x50
	[SerializeField]
	private bool m_WorldDrawing; //Field offset: 0x54
	[SerializeField]
	private bool m_CollideConnected; //Field offset: 0x55

	public static PhysicsFixedJointDefinition defaultDefinition
	{
		 get { } //Length: 132
	}

	public PhysicsFixedJointDefinition() { }

	public PhysicsFixedJointDefinition(bool useSettings) { }

	public static PhysicsFixedJointDefinition get_defaultDefinition() { }

}

