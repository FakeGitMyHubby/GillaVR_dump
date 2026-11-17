namespace UnityEngine;

[IsReadOnly]
[UsedByNativeCode]
public struct ContactPair
{
	internal readonly EntityId m_ColliderID; //Field offset: 0x0
	internal readonly EntityId m_OtherColliderID; //Field offset: 0x8
	internal readonly nint m_StartPtr; //Field offset: 0x10
	internal readonly uint m_NbPoints; //Field offset: 0x18
	internal readonly CollisionPairFlags m_Flags; //Field offset: 0x1C
	internal readonly CollisionPairEventFlags m_Events; //Field offset: 0x1E
	internal readonly Vector3 m_ImpulseSum; //Field offset: 0x20

	public Collider collider
	{
		 get { } //Length: 136
	}

	public EntityId colliderEntityId
	{
		 get { } //Length: 8
	}

	internal bool hasRemovedCollider
	{
		 get { } //Length: 16
	}

	public bool isCollisionEnter
	{
		 get { } //Length: 12
	}

	public bool isCollisionExit
	{
		 get { } //Length: 12
	}

	public bool isCollisionStay
	{
		 get { } //Length: 12
	}

	public Collider otherCollider
	{
		 get { } //Length: 136
	}

	public EntityId otherColliderEntityId
	{
		 get { } //Length: 8
	}

	internal int ExtractContactsArray(ContactPoint[] managedContainer, bool flipped) { }

	public Collider get_collider() { }

	public EntityId get_colliderEntityId() { }

	internal bool get_hasRemovedCollider() { }

	public bool get_isCollisionEnter() { }

	public bool get_isCollisionExit() { }

	public bool get_isCollisionStay() { }

	public Collider get_otherCollider() { }

	public EntityId get_otherColliderEntityId() { }

	public ContactPairPoint GetContactPoint(int index) { }

	internal ContactPairPoint* GetContactPoint_Internal(int index) { }

}

