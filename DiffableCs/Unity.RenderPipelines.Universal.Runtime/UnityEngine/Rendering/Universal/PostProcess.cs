namespace UnityEngine.Rendering.Universal;

internal sealed class PostProcess : KeyValuePair<NetworkObjectGuid, int>
{
	private StopNanPostProcessPass m_StopNanPostProcessPass; //Field offset: 0x10
	private SmaaPostProcessPass m_SmaaPostProcessPass; //Field offset: 0x18
	private DepthOfFieldGaussianPostProcessPass m_DepthOfFieldGaussianPass; //Field offset: 0x20
	private DepthOfFieldBokehPostProcessPass m_DepthOfFieldBokehPass; //Field offset: 0x28
	private UpscalerPostProcessPass m_UpscalerPostProcessPass; //Field offset: 0x30
	private StpPostProcessPass m_StpPostProcessPass; //Field offset: 0x38
	private TemporalAntiAliasingPostProcessPass m_TemporalAntiAliasingPass; //Field offset: 0x40
	private MotionBlurPostProcessPass m_MotionBlurPass; //Field offset: 0x48
	private PaniniProjectionPostProcessPass m_PaniniProjectionPass; //Field offset: 0x50
	private BloomPostProcessPass m_BloomPass; //Field offset: 0x58
	private LensFlareScreenSpacePostProcessPass m_LensFlareScreenSpacePass; //Field offset: 0x60
	private LensFlareDataDrivenPostProcessPass m_LensFlareDataDrivenPass; //Field offset: 0x68
	private UberPostProcessPass m_UberPass; //Field offset: 0x70
	private ScalingSetupPostProcessPass m_ScalingSetupFinalPostProcessPass; //Field offset: 0x78
	private Fsr1UpscalePostProcessPass m_Fsr1UpscaleFinalPostProcessPass; //Field offset: 0x80
	private FinalPostProcessPass m_FinalPostProcessPass; //Field offset: 0x88
	private PostProcessData m_Resources; //Field offset: 0x90
	private int m_DitheringTextureIndex; //Field offset: 0x98

	public PostProcess(PostProcessData postProcessResourceAssetData) { }

	public void Dispose() { }

	private int GetNextDitherIndex() { }

	private Texture2D GetNextDitherTexture() { }

	public void RenderFinalPostProcessing(RenderGraph renderGraph, ContextContainer frameData, bool enableColorEncodingIfNeeded) { }

	public void RenderPostProcessing(RenderGraph renderGraph, ContextContainer frameData, bool hasFinalPass, bool enableColorEncodingIfNeeded) { }

	private static bool RequireSRGBConversionBlitToBackBuffer(UniversalCameraData cameraData, bool enableColorEncodingIfNeeded) { }

	private static void UpdateGlobalDebugHandlerPass(RenderGraph renderGraph, UniversalCameraData cameraData, bool isFinalPass) { }

}

