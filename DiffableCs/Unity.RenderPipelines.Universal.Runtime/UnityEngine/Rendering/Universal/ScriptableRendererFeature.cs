namespace UnityEngine.Rendering.Universal;

[ExcludeFromPreset]
public abstract class ScriptableRendererFeature : ScriptableObject, T
{
	public enum MaskSize : int
	{
		Bits8 = null,
		Bits16 = null,
		Bits24 = null,
		Bits32 = null,
	}

	[HideInInspector]
	[SerializeField]
	private bool m_Active; //Field offset: 0x18
	[CompilerGenerated]
	private RenderingFeatures <supportedRenderingFeatures>k__BackingField; //Field offset: 0x20

	public bool isActive
	{
		 get { } //Length: 8
	}

	internal RenderingFeatures supportedRenderingFeatures
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("This property is not used. #from(6000.3)", False)]
	protected virtual IntermediateTextureUsage useIntermediateTextures
	{
		 get { } //Length: 8
	}

	protected ScriptableRendererFeature() { }

	public abstract void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public abstract void Create() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public bool get_isActive() { }

	[CompilerGenerated]
	internal RenderingFeatures get_supportedRenderingFeatures() { }

	protected virtual IntermediateTextureUsage get_useIntermediateTextures() { }

	public virtual void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData) { }

	private void OnEnable() { }

	private void OnValidate() { }

	internal virtual bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out Event atEvent, out MaskSize maskSize) { }

	[CompilerGenerated]
	internal void set_supportedRenderingFeatures(RenderingFeatures value) { }

	public void SetActive(bool active) { }

}

