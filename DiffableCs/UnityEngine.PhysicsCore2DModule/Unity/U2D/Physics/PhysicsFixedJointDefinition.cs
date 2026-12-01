namespace Unity.U2D.Physics;

public struct PhysicsFixedJointDefinition
{
	private PhysicsBody m_BodyA; //Field offset: 0x0
	private PhysicsBody m_BodyB; //Field offset: 0x8
	private PhysicsTransform m_LocalAnchorA; //Field offset: 0x10
	private PhysicsTransform m_LocalAnchorB; //Field offset: 0x20
	private float m_LinearFrequency; //Field offset: 0x30
	private float m_LinearDamping; //Field offset: 0x34
	private float m_AngularFrequency; //Field offset: 0x38
	private float m_AngularDamping; //Field offset: 0x3C
	private float m_ForceThreshold; //Field offset: 0x40
	private float m_TorqueThreshold; //Field offset: 0x44
	private float m_TuningFrequency; //Field offset: 0x48
	private float m_TuningDamping; //Field offset: 0x4C
	private float m_DrawScale; //Field offset: 0x50
	private bool m_WorldDrawing; //Field offset: 0x54
	private bool m_CollideConnected; //Field offset: 0x55

	public static PhysicsFixedJointDefinition defaultDefinition
	{
		 get { } //Length: 132
	}

	public PhysicsFixedJointDefinition() { }

	public PhysicsFixedJointDefinition(bool useSettings) { }

	public static PhysicsFixedJointDefinition get_defaultDefinition() { }

}

