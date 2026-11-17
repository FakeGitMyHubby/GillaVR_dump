namespace UnityEngine;

[IsReadOnly]
[UsedByNativeCode]
public struct ContactPairHeader
{
	internal readonly EntityId m_BodyID; //Field offset: 0x0
	internal readonly EntityId m_OtherBodyID; //Field offset: 0x8
	internal readonly nint m_StartPtr; //Field offset: 0x10
	internal readonly uint m_NbPairs; //Field offset: 0x18
	internal readonly CollisionPairHeaderFlags m_Flags; //Field offset: 0x1C
	internal readonly Vector3 m_ThisBodyLinearVelocity; //Field offset: 0x20
	internal readonly Vector3 m_ThisBodyAngularVelocity; //Field offset: 0x2C
	internal readonly Vector3 m_OtherBodyLinearVelocity; //Field offset: 0x38
	internal readonly Vector3 m_OtherBodyAngularVelocity; //Field offset: 0x44

	public Component body
	{
		 get { } //Length: 88
	}

	public Vector3 bodyLinearVelocity
	{
		 get { } //Length: 12
	}

	internal bool hasRemovedBody
	{
		 get { } //Length: 16
	}

	public Component otherBody
	{
		 get { } //Length: 88
	}

	public Vector3 otherBodyLinearVelocity
	{
		 get { } //Length: 12
	}

	public Component get_body() { }

	public Vector3 get_bodyLinearVelocity() { }

	internal bool get_hasRemovedBody() { }

	public Component get_otherBody() { }

	public Vector3 get_otherBodyLinearVelocity() { }

	public ContactPair GetContactPair(int index) { }

	internal ContactPair* GetContactPair_Internal(int index) { }

}

