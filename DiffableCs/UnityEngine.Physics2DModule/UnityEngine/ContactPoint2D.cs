namespace UnityEngine;

public struct ContactPoint2D
{
	private Vector2 m_Point; //Field offset: 0x0
	private Vector2 m_Normal; //Field offset: 0x8
	private Vector2 m_RelativeVelocity; //Field offset: 0x10
	private float m_Friction; //Field offset: 0x18
	private float m_Bounciness; //Field offset: 0x1C
	private float m_Separation; //Field offset: 0x20
	private float m_NormalImpulse; //Field offset: 0x24
	private float m_TangentImpulse; //Field offset: 0x28
	private EntityId m_Collider; //Field offset: 0x30
	private EntityId m_OtherCollider; //Field offset: 0x38
	private EntityId m_Rigidbody; //Field offset: 0x40
	private EntityId m_OtherRigidbody; //Field offset: 0x48
	private int m_Enabled; //Field offset: 0x50

	public Vector2 normal
	{
		 get { } //Length: 8
	}

	public Vector2 get_normal() { }

}

