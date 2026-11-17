namespace UnityEngine.Rendering.Universal;

public struct RenderingData
{
	internal ContextContainer frameData; //Field offset: 0x0
	public CameraData cameraData; //Field offset: 0x8
	public LightData lightData; //Field offset: 0x10
	public ShadowData shadowData; //Field offset: 0x18
	public PostProcessingData postProcessingData; //Field offset: 0x20

	public CullingResults cullResults
	{
		 get { } //Length: 92
	}

	public PerObjectData perObjectData
	{
		 get { } //Length: 92
	}

	public bool postProcessingEnabled
	{
		 get { } //Length: 92
	}

	[Obsolete("supportsDynamicBatching is deprecated and will be removed in a future release. #from(6000.5)", False)]
	public bool supportsDynamicBatching
	{
		 get { } //Length: 92
	}

	internal UniversalRenderingData universalRenderingData
	{
		 get { } //Length: 80
	}

	internal RenderingData(ContextContainer frameData) { }

	public CullingResults get_cullResults() { }

	public PerObjectData get_perObjectData() { }

	public bool get_postProcessingEnabled() { }

	public bool get_supportsDynamicBatching() { }

	internal UniversalRenderingData get_universalRenderingData() { }

}

