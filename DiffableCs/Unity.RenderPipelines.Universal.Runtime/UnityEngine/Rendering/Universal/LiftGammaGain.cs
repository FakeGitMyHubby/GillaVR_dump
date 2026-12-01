namespace UnityEngine.Rendering.Universal;

public sealed class LiftGammaGain : VolumeComponent, KeyValuePair<LifecycleScopeKey, __Canon>
{
	public Vector4Parameter lift; //Field offset: 0x38
	public Vector4Parameter gamma; //Field offset: 0x40
	public Vector4Parameter gain; //Field offset: 0x48

	public LiftGammaGain() { }

	public bool IsActive() { }

	public bool IsTileCompatible() { }

}

