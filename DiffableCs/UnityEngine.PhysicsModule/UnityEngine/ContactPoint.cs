namespace UnityEngine;

public struct ContactPoint
{
	internal Vector3 m_Point; //Field offset: 0x0
	internal Vector3 m_Normal; //Field offset: 0xC
	internal Vector3 m_Impulse; //Field offset: 0x18
	internal EntityId m_ThisColliderEntityId; //Field offset: 0x28
	internal EntityId m_OtherColliderEntityId; //Field offset: 0x30
	internal float m_Separation; //Field offset: 0x38

	public Vector3 normal
	{
		 get { } //Length: 12
	}

	public Vector3 point
	{
		 get { } //Length: 12
	}

	internal ContactPoint(Vector3 point, Vector3 normal, Vector3 impulse, float separation, EntityId thisEntityId, EntityId otherEntityId) { }

	public Vector3 get_normal() { }

	public Vector3 get_point() { }

}

