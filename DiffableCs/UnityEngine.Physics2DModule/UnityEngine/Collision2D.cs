namespace UnityEngine;

[RequiredByNativeCode]
public class Collision2D
{
	internal EntityId m_Collider; //Field offset: 0x10
	internal EntityId m_OtherCollider; //Field offset: 0x18
	internal EntityId m_Rigidbody; //Field offset: 0x20
	internal EntityId m_OtherRigidbody; //Field offset: 0x28
	internal Vector2 m_RelativeVelocity; //Field offset: 0x30
	internal int m_Enabled; //Field offset: 0x38
	internal int m_ContactCount; //Field offset: 0x3C
	internal ContactPoint2D[] m_ReusedContacts; //Field offset: 0x40
	internal ContactPoint2D[] m_LegacyContacts; //Field offset: 0x48

	public int contactCount
	{
		 get { } //Length: 8
	}

	public Vector2 relativeVelocity
	{
		 get { } //Length: 8
	}

	public Collision2D() { }

	[RequiredByNativeCode]
	internal void AssignFields(EntityId collider, EntityId otherCollider, EntityId rigidbody, EntityId otherRigidbody, Vector2 relativeVelocity, int enabled, int contactCount, ContactPoint2D[] reusedContacts, ContactPoint2D[] legacyContacts) { }

	[RequiredByNativeCode]
	internal static Collision2D CreateNew(EntityId collider, EntityId otherCollider, EntityId rigidbody, EntityId otherRigidbody, Vector2 relativeVelocity, int enabled, int contactCount, ContactPoint2D[] reusedContacts, ContactPoint2D[] legacyContacts) { }

	public int get_contactCount() { }

	public Vector2 get_relativeVelocity() { }

	public ContactPoint2D GetContact(int index) { }

	private ContactPoint2D[] GetContacts_Internal() { }

}

