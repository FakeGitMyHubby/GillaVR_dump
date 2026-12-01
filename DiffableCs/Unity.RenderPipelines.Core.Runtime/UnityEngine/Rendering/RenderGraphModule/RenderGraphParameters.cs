namespace UnityEngine.Rendering.RenderGraphModule;

public struct RenderGraphParameters
{
	public string executionName; //Field offset: 0x0
	public EntityId executionId; //Field offset: 0x8
	public bool generateDebugData; //Field offset: 0x10
	public int currentFrameIndex; //Field offset: 0x14
	public bool rendererListCulling; //Field offset: 0x18
	public ScriptableRenderContext scriptableRenderContext; //Field offset: 0x20
	public CommandBuffer commandBuffer; //Field offset: 0x28
	internal bool invalidContextForTesting; //Field offset: 0x30
	public RenderTextureUVOriginStrategy renderTextureUVOriginStrategy; //Field offset: 0x34

}

