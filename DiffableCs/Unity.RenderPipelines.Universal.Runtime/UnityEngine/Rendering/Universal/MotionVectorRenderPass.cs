namespace UnityEngine.Rendering.Universal;

internal sealed class MotionVectorRenderPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, UnsafeGraphContext> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__2_0(PassData data, UnsafeGraphContext context) { }

	}

	public class MotionMatrixPassData
	{
		public MotionVectorsPersistentData motionData; //Field offset: 0x10
		public XRPass xr; //Field offset: 0x18

		public MotionMatrixPassData() { }

	}

	private class PassData
	{
		internal Camera camera; //Field offset: 0x10
		internal XRPass xr; //Field offset: 0x18
		internal TextureHandle cameraDepth; //Field offset: 0x20
		internal Material cameraMaterial; //Field offset: 0x30
		internal RendererListHandle rendererListHdl; //Field offset: 0x38
		internal RendererList rendererList; //Field offset: 0x48

		public PassData() { }

	}

	internal const string k_MotionVectorTextureName = null; //Field offset: 0x0
	internal const string k_MotionVectorDepthTextureName = null; //Field offset: 0x0
	internal const GraphicsFormat k_TargetFormat = null; //Field offset: 0x0
	public const string k_MotionVectorsLightModeTag = null; //Field offset: 0x0
	private static readonly string[] s_ShaderTags; //Field offset: 0x0
	private static readonly int s_CameraDepthTextureID; //Field offset: 0x8
	private static readonly ProfilingSampler s_SetMotionMatrixProfilingSampler; //Field offset: 0x10
	private readonly Material m_CameraMaterial; //Field offset: 0x60
	private readonly FilteringSettings m_FilteringSettings; //Field offset: 0x68

	private static MotionVectorRenderPass() { }

	internal MotionVectorRenderPass(RenderPassEvent evt, Material cameraMaterial, LayerMask opaqueLayerMask) { }

	private static void DrawCameraMotionVectors(RasterCommandBuffer cmd, XRPass xr, Material cameraMaterial) { }

	private static void DrawObjectMotionVectors(RasterCommandBuffer cmd, XRPass xr, ref RendererList rendererList) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList) { }

	private static DrawingSettings GetDrawingSettings(Camera camera, bool supportsDynamicBatching) { }

	private void InitPassData(ref PassData passData, UniversalCameraData cameraData) { }

	private void InitRendererLists(ref PassData passData, ref CullingResults cullResults, bool supportsDynamicBatching, RenderGraph renderGraph) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData, in TextureHandle cameraDepthTexture, in TextureHandle motionVectorColor, in TextureHandle motionVectorDepth) { }

	internal static void SetRenderGraphMotionVectorGlobalMatrices(RenderGraph renderGraph, UniversalCameraData cameraData) { }

}

