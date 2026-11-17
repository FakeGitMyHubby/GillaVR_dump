namespace UnityEngine;

public struct JointLimits
{
	private float m_Min; //Field offset: 0x0
	private float m_Max; //Field offset: 0x4
	private float m_Bounciness; //Field offset: 0x8
	private float m_BounceMinVelocity; //Field offset: 0xC
	private float m_ContactDistance; //Field offset: 0x10
	[EditorBrowsable(1)]
	[Obsolete("minBounce and maxBounce are replaced by a single JointLimits.bounciness for both limit ends.", True)]
	public float minBounce; //Field offset: 0x14
	[EditorBrowsable(1)]
	[Obsolete("minBounce and maxBounce are replaced by a single JointLimits.bounciness for both limit ends.", True)]
	public float maxBounce; //Field offset: 0x18

	public float contactDistance
	{
		 set { } //Length: 8
	}

	public float max
	{
		 set { } //Length: 8
	}

	public float min
	{
		 set { } //Length: 8
	}

	public void set_contactDistance(float value) { }

	public void set_max(float value) { }

	public void set_min(float value) { }

}

