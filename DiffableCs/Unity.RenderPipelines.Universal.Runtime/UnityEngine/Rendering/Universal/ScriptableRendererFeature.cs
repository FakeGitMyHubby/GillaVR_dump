namespace UnityEngine.Rendering.Universal;

public abstract class ScriptableRendererFeature : ScriptableObject, KeyValuePair<PlayerRef, Vector2>
{
	public enum MaskSize : int
	{
		Bits8 = null,
		Bits16 = null,
		Bits24 = null,
		Bits32 = null,
	}

	private bool m_Active; //Field offset: 0x18
	private RenderingFeatures <supportedRenderingFeatures>k__BackingField; //Field offset: 0x20

	public bool isActive
	{
		 get { } //Length: 8
	}

	internal RenderingFeatures supportedRenderingFeatures
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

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

	internal RenderingFeatures get_supportedRenderingFeatures() { }

	protected virtual IntermediateTextureUsage get_useIntermediateTextures() { }

	public virtual void OnCameraPreCull(ScriptableRenderer renderer, in CameraData cameraData) { }

	private void OnEnable() { }

	private void OnValidate() { }

	internal virtual bool RequireRenderingLayers(bool isDeferred, bool needsGBufferAccurateNormals, out Event atEvent, out MaskSize maskSize) { }

	internal void set_supportedRenderingFeatures(RenderingFeatures value) { }

	public void SetActive(bool active) { }

}

