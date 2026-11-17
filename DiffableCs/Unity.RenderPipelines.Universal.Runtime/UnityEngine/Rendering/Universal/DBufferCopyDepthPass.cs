namespace UnityEngine.Rendering.Universal;

internal class DBufferCopyDepthPass : CopyDepthPass
{

	public DBufferCopyDepthPass(RenderPassEvent evt, Shader copyDepthShader, bool shouldClear = null) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

