namespace UnityEngine.Rendering.Universal;

public sealed class ColorLookup : VolumeComponent, KeyValuePair<InternedString, PrecompiledLayout>
{
	public TextureParameter texture; //Field offset: 0x38
	public ClampedFloatParameter contribution; //Field offset: 0x40

	public ColorLookup() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

	public bool ValidateLUT() { }

}

