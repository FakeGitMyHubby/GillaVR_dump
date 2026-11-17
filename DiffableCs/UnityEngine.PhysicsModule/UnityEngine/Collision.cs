namespace UnityEngine;

public class Collision
{
	private ContactPairHeader m_Header; //Field offset: 0x10
	private ContactPair m_Pair; //Field offset: 0x60
	private bool m_Flipped; //Field offset: 0x90
	private ContactPoint[] m_LegacyContacts; //Field offset: 0x98

	public int contactCount
	{
		 get { } //Length: 8
	}

	internal bool Flipped
	{
		 set { } //Length: 8
	}

	public Vector3 relativeVelocity
	{
		 get { } //Length: 60
	}

	public Collision() { }

	internal Collision(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	public int get_contactCount() { }

	public Vector3 get_relativeVelocity() { }

	public ContactPoint GetContact(int index) { }

	internal void Reuse(in ContactPairHeader header, in ContactPair pair) { }

	internal void set_Flipped(bool value) { }

}

