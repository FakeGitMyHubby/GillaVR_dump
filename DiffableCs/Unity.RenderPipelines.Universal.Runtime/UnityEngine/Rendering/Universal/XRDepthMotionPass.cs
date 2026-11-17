namespace UnityEngine.Rendering.Universal;

public class XRDepthMotionPass : ScriptableRenderPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Render>b__8_0(PassData data, RasterGraphContext context) { }

	}

	private class PassData
	{
		internal RendererListHandle objMotionRendererList; //Field offset: 0x10
		internal RendererListHandle objTransparentMotionRendererList; //Field offset: 0x1C
		internal Matrix4x4[] previousViewProjectionStereo; //Field offset: 0x28
		internal Matrix4x4[] viewProjectionStereo; //Field offset: 0x30
		internal Material xrMotionVector; //Field offset: 0x38

		public PassData() { }

	}

	public const string k_MotionOnlyShaderTagIdName = null; //Field offset: 0x0
	private static readonly ShaderTagId k_MotionOnlyShaderTagId; //Field offset: 0x0
	private const int k_XRViewCount = null; //Field offset: 0x0
	private const int k_XRViewCountPerPass = null; //Field offset: 0x0
	private static readonly int k_SpaceWarpNDCModifier; //Field offset: 0x4
	private RTHandle m_XRMotionVectorColor; //Field offset: 0x60
	private TextureHandle xrMotionVectorColor; //Field offset: 0x68
	private RTHandle m_XRMotionVectorDepth; //Field offset: 0x78
	private TextureHandle xrMotionVectorDepth; //Field offset: 0x80
	private bool m_XRSpaceWarpRightHandedNDC; //Field offset: 0x90
	private LayerMask m_transparentlayerMask; //Field offset: 0x94
	private Matrix4x4[] m_StagingMatrixArray; //Field offset: 0x98
	private Matrix4x4[] m_PreviousStagingMatrixArray; //Field offset: 0xA0
	private Matrix4x4[] m_ViewProjection; //Field offset: 0xA8
	private Matrix4x4[] m_PreviousViewProjection; //Field offset: 0xB0
	private int m_LastFrameIndex; //Field offset: 0xB8
	private Material m_XRMotionVectorMaterial; //Field offset: 0xC0

	private static XRDepthMotionPass() { }

	public XRDepthMotionPass(RenderPassEvent evt, Shader xrMotionVector, LayerMask transparentLayerMask) { }

	public void Dispose() { }

	private static DrawingSettings GetObjectMotionDrawingSettings(Camera camera, bool isTransparent = null) { }

	private void ImportXRMotionColorAndDepth(RenderGraph renderGraph, UniversalCameraData cameraData) { }

	private void InitObjectMotionRendererLists(ref PassData passData, ref CullingResults cullResults, RenderGraph renderGraph, Camera camera) { }

	private void InitPassData(ref PassData passData, UniversalCameraData cameraData) { }

	private void InitTransparentObjectMotionRendererLists(ref PassData passData, ref CullingResults cullResults, RenderGraph renderGraph, Camera camera) { }

	internal void Render(RenderGraph renderGraph, ContextContainer frameData) { }

	private void ResetMotionData() { }

	public void Update(ref UniversalCameraData cameraData) { }

}

