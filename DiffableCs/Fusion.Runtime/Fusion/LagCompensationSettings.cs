namespace Fusion;

public class LagCompensationSettings
{
	public bool Enabled; //Field offset: 0x10
	public int HitboxBufferLengthInMs; //Field offset: 0x14
	public int HitboxDefaultCapacity; //Field offset: 0x18
	public int CachedStaticCollidersSize; //Field offset: 0x1C

	public float ExpansionFactor
	{
		 get { } //Length: 12
	}

	public bool Optimize
	{
		 get { } //Length: 8
	}

	public LagCompensationSettings() { }

	public float get_ExpansionFactor() { }

	public bool get_Optimize() { }

}

