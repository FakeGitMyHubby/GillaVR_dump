namespace UnityEngine.Rendering.Universal.Internal;

public class CopyDepthPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <AddDownsampleAndCopyColorRenderPass>b__16_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal TextureHandle source; //Field offset: 0x10
		internal TextureHandle destination; //Field offset: 0x20
		internal UniversalCameraData cameraData; //Field offset: 0x30
		internal Material copyDepthMaterial; //Field offset: 0x38
		internal bool copyResolvedDepth; //Field offset: 0x40
		internal bool copyToDepth; //Field offset: 0x41
		internal bool setViewport; //Field offset: 0x42

		public PassData() { }

	}

	private static class ShaderConstants
	{
		public static readonly int _CameraDepthAttachment; //Field offset: 0x0
		public static readonly int _CameraDepthTexture; //Field offset: 0x4
		public static readonly int _ZWriteShaderHandle; //Field offset: 0x8

		private static ShaderConstants() { }

	}

	[CompilerGenerated]
	private bool <CopyToDepthXR>k__BackingField; //Field offset: 0x5C
	private Material m_CopyDepthMaterial; //Field offset: 0x60

	internal bool CopyToDepthXR
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CopyDepthPass(RenderPassEvent evt, Shader copyDepthShader, bool shouldClear = null, bool copyToDepth = null, bool copyResolvedDepth = null, string customPassName = null) { }

	public void Dispose() { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RTHandle source, Vector4 scaleBias) { }

	[CompilerGenerated]
	internal bool get_CopyToDepthXR() { }

	public void Render(RenderGraph renderGraph, ContextContainer frameData, TextureHandle destination, TextureHandle source, bool bindAsCameraDepth = null, string passName = null) { }

	public void Render(RenderGraph renderGraph, TextureHandle destination, TextureHandle source, UniversalResourceData resourceData, UniversalCameraData cameraData, bool bindAsCameraDepth = null, string passName = null) { }

	[CompilerGenerated]
	internal void set_CopyToDepthXR(bool value) { }

	public void Setup(RTHandle source, RTHandle destination) { }

}

