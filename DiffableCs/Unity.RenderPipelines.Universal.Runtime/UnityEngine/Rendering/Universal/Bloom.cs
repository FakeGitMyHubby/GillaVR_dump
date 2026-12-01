namespace UnityEngine.Rendering.Universal;

public sealed class Bloom : VolumeComponent, KeyValuePair<nint, __Canon>
{
	public ClampedIntParameter skipIterations; //Field offset: 0x38
	public MinFloatParameter threshold; //Field offset: 0x40
	public MinFloatParameter intensity; //Field offset: 0x48
	public ClampedFloatParameter scatter; //Field offset: 0x50
	public MinFloatParameter clamp; //Field offset: 0x58
	public ColorParameter tint; //Field offset: 0x60
	public BoolParameter highQualityFiltering; //Field offset: 0x68
	public BloomFilterModeParameter filter; //Field offset: 0x70
	public DownscaleParameter downscale; //Field offset: 0x78
	public ClampedIntParameter maxIterations; //Field offset: 0x80
	public TextureParameter dirtTexture; //Field offset: 0x88
	public MinFloatParameter dirtIntensity; //Field offset: 0x90

	public Bloom() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

