namespace UnityEngine;

[NativeClass("ScriptingContactPoint2D", "struct ScriptingContactPoint2D;")]
[NativeHeader("Modules/Physics2D/Public/PhysicsScripting2D.h")]
[RequiredByNativeCode(Optional = False, GenerateProxy = False)]
public struct ContactPoint2D
{
	[NativeName("point")]
	private Vector2 m_Point; //Field offset: 0x0
	[NativeName("normal")]
	private Vector2 m_Normal; //Field offset: 0x8
	[NativeName("relativeVelocity")]
	private Vector2 m_RelativeVelocity; //Field offset: 0x10
	[NativeName("friction")]
	private float m_Friction; //Field offset: 0x18
	[NativeName("bounciness")]
	private float m_Bounciness; //Field offset: 0x1C
	[NativeName("separation")]
	private float m_Separation; //Field offset: 0x20
	[NativeName("normalImpulse")]
	private float m_NormalImpulse; //Field offset: 0x24
	[NativeName("tangentImpulse")]
	private float m_TangentImpulse; //Field offset: 0x28
	[NativeName("collider")]
	private EntityId m_Collider; //Field offset: 0x30
	[NativeName("otherCollider")]
	private EntityId m_OtherCollider; //Field offset: 0x38
	[NativeName("rigidbody")]
	private EntityId m_Rigidbody; //Field offset: 0x40
	[NativeName("otherRigidbody")]
	private EntityId m_OtherRigidbody; //Field offset: 0x48
	[NativeName("enabled")]
	private int m_Enabled; //Field offset: 0x50

	public Vector2 normal
	{
		 get { } //Length: 8
	}

	public Vector2 get_normal() { }

}

