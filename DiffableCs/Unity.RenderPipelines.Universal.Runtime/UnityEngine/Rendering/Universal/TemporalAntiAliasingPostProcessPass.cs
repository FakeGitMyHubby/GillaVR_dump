namespace UnityEngine.Rendering.Universal;

internal sealed class TemporalAntiAliasingPostProcessPass : PostProcessPass
{
	public static class ShaderConstants
	{

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70

	public TemporalAntiAliasingPostProcessPass(Shader shader) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

