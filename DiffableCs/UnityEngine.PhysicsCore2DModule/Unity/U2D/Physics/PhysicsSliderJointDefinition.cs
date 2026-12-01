namespace Unity.U2D.Physics;

public struct PhysicsSliderJointDefinition
{
	private PhysicsBody m_BodyA; //Field offset: 0x0
	private PhysicsBody m_BodyB; //Field offset: 0x8
	private PhysicsTransform m_LocalAnchorA; //Field offset: 0x10
	private PhysicsTransform m_LocalAnchorB; //Field offset: 0x20
	private bool m_EnableSpring; //Field offset: 0x30
	private float m_SpringTargetTranslation; //Field offset: 0x34
	private float m_SpringFrequency; //Field offset: 0x38
	private float m_SpringDamping; //Field offset: 0x3C
	private bool m_EnableMotor; //Field offset: 0x40
	private float m_MotorSpeed; //Field offset: 0x44
	private float m_MaxMotorForce; //Field offset: 0x48
	private bool m_EnableLimit; //Field offset: 0x4C
	private float m_LowerTranslationLimit; //Field offset: 0x50
	private float m_UpperTranslationLimit; //Field offset: 0x54
	private float m_ForceThreshold; //Field offset: 0x58
	private float m_TorqueThreshold; //Field offset: 0x5C
	private float m_TuningFrequency; //Field offset: 0x60
	private float m_TuningDamping; //Field offset: 0x64
	private float m_DrawScale; //Field offset: 0x68
	private bool m_WorldDrawing; //Field offset: 0x6C
	private bool m_CollideConnected; //Field offset: 0x6D

	public static PhysicsSliderJointDefinition defaultDefinition
	{
		 get { } //Length: 128
	}

	public PhysicsSliderJointDefinition() { }

	public PhysicsSliderJointDefinition(bool useSettings) { }

	public static PhysicsSliderJointDefinition get_defaultDefinition() { }

}

