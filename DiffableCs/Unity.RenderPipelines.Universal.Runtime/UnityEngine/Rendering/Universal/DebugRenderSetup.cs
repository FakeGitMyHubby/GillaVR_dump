namespace UnityEngine.Rendering.Universal;

internal class DebugRenderSetup : KeyValuePair<int, StreamableCellDesc>
{
	private readonly DebugHandler m_DebugHandler; //Field offset: 0x10
	private readonly FilteringSettings m_FilteringSettings; //Field offset: 0x18
	private readonly int m_Index; //Field offset: 0x38

	private DebugDisplaySettingsLighting LightingSettings
	{
		 get { } //Length: 36
	}

	private DebugDisplaySettingsMaterial MaterialSettings
	{
		 get { } //Length: 36
	}

	private DebugDisplaySettingsRendering RenderingSettings
	{
		 get { } //Length: 36
	}

	internal DebugRenderSetup(DebugHandler debugHandler, int index, FilteringSettings filteringSettings) { }

	internal void Begin(RasterCommandBuffer cmd) { }

	internal DrawingSettings CreateDrawingSettings(DrawingSettings drawingSettings) { }

	internal void CreateRendererList(RenderGraph renderGraph, ref CullingResults cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock renderStateBlock, ref RendererListHandle rendererListHdl) { }

	public void Dispose() { }

	internal void DrawWithRendererList(RasterCommandBuffer cmd, ref RendererList rendererList) { }

	internal void End(RasterCommandBuffer cmd) { }

	private DebugDisplaySettingsLighting get_LightingSettings() { }

	private DebugDisplaySettingsMaterial get_MaterialSettings() { }

	private DebugDisplaySettingsRendering get_RenderingSettings() { }

	internal int GetIndex() { }

	internal RenderStateBlock GetRenderStateBlock(RenderStateBlock renderStateBlock) { }

}

