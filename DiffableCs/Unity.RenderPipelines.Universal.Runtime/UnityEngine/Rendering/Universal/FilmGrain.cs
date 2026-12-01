namespace UnityEngine.Rendering.Universal;

public sealed class FilmGrain : VolumeComponent, KeyValuePair<JsonProperty, PropertyPresence>
{
	public FilmGrainLookupParameter type; //Field offset: 0x38
	public ClampedFloatParameter intensity; //Field offset: 0x40
	public ClampedFloatParameter response; //Field offset: 0x48
	public NoInterpTextureParameter texture; //Field offset: 0x50

	public FilmGrain() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

