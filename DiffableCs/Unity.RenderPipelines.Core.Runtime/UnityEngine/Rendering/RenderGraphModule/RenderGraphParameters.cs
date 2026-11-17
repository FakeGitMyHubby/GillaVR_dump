namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
public struct RenderGraphParameters
{
	[Obsolete("Not used anymore. The debugging tools use the name of the object identified by executionId. #from(6000.3)")]
	public string executionName; //Field offset: 0x0
	public EntityId executionId; //Field offset: 0x8
	public bool generateDebugData; //Field offset: 0x10
	public int currentFrameIndex; //Field offset: 0x14
	[Obsolete("Not supported anymore. Syncing with culling system brings performance regressions in most cases. #from(6000.5)")]
	public bool rendererListCulling; //Field offset: 0x18
	public ScriptableRenderContext scriptableRenderContext; //Field offset: 0x20
	public CommandBuffer commandBuffer; //Field offset: 0x28
	internal bool invalidContextForTesting; //Field offset: 0x30
	public RenderTextureUVOriginStrategy renderTextureUVOriginStrategy; //Field offset: 0x34

}

