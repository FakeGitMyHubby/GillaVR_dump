//Type is in global namespace

public class OnTilePostProcessFeature : ScriptableRendererFeature
{
	private PostProcessData m_PostProcessData; //Field offset: 0x28
	private RenderPassEvent postProcessingEvent; //Field offset: 0x30
	private Material m_OnTilePostProcessMaterial; //Field offset: 0x38
	private ColorGradingLutPass m_ColorGradingLutPass; //Field offset: 0x40
	private OnTilePostProcessPass m_OnTilePostProcessPass; //Field offset: 0x48

	public OnTilePostProcessFeature() { }

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public override void Create() { }

	protected override void Dispose(bool disposing) { }

	private bool TryLoadResources() { }

}

