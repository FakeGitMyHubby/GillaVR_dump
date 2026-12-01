namespace UnityEngine.Rendering.Universal;

public sealed class ShadowsMidtonesHighlights : VolumeComponent, KeyValuePair<NetworkId, NetworkObjectHeaderPtr>
{
	public Vector4Parameter shadows; //Field offset: 0x38
	public Vector4Parameter midtones; //Field offset: 0x40
	public Vector4Parameter highlights; //Field offset: 0x48
	public MinFloatParameter shadowsStart; //Field offset: 0x50
	public MinFloatParameter shadowsEnd; //Field offset: 0x58
	public MinFloatParameter highlightsStart; //Field offset: 0x60
	public MinFloatParameter highlightsEnd; //Field offset: 0x68

	public ShadowsMidtonesHighlights() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

