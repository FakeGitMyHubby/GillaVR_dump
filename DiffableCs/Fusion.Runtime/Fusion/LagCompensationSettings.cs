namespace Fusion;

public class LagCompensationSettings
{
	[InlineHelp]
	public bool Enabled; //Field offset: 0x10
	[InlineHelp]
	[RangeEx(30, 800, ClampMax = False)]
	[Unit(3)]
	[WarnIf("HitboxBufferLengthInMs", 450, "Recommended value exceeded. Larger buffers are only required to accommodate high latency players or large client interpolation delays. Keeping this value high will increase server memory usage and punishes low latency players.", 5)]
	public int HitboxBufferLengthInMs; //Field offset: 0x14
	[FormerlySerializedAs("HitboxCapacity")]
	[InlineHelp]
	[RangeEx(16, 1024, ClampMax = False, UseSlider = False)]
	[Unit(18)]
	public int HitboxDefaultCapacity; //Field offset: 0x18
	[InlineHelp]
	[Unit(18)]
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

