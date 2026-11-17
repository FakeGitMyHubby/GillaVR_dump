namespace UnityEngine.Rendering.Universal;

public struct CameraData
{
	private ContextContainer frameData; //Field offset: 0x0

	public bool allowHDROutput
	{
		 get { } //Length: 92
	}

	public AntialiasingMode antialiasing
	{
		 get { } //Length: 92
	}

	public AntialiasingQuality antialiasingQuality
	{
		 get { } //Length: 92
	}

	internal float aspectRatio
	{
		 get { } //Length: 92
	}

	public Color backgroundColor
	{
		 get { } //Length: 92
	}

	public Camera baseCamera
	{
		 get { } //Length: 92
	}

	public Camera camera
	{
		 get { } //Length: 92
	}

	public RenderTextureDescriptor cameraTargetDescriptor
	{
		 get { } //Length: 92
	}

	public CameraType cameraType
	{
		 get { } //Length: 92
	}

	public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions
	{
		 get { } //Length: 92
	}

	public bool clearDepth
	{
		 get { } //Length: 92
	}

	public SortingCriteria defaultOpaqueSortFlags
	{
		 get { } //Length: 92
	}

	internal bool fsrOverrideSharpness
	{
		 get { } //Length: 92
	}

	internal float fsrSharpness
	{
		 get { } //Length: 92
	}

	internal HDRColorBufferPrecision hdrColorBufferPrecision
	{
		 get { } //Length: 92
	}

	public ColorGamut hdrDisplayColorGamut
	{
		 get { } //Length: 92
	}

	public HDRDisplayInformation hdrDisplayInformation
	{
		 get { } //Length: 92
	}

	public UniversalCameraHistory historyManager
	{
		 get { } //Length: 92
	}

	internal ImageScalingMode imageScalingMode
	{
		 get { } //Length: 92
	}

	public bool isAlphaOutputEnabled
	{
		 get { } //Length: 92
	}

	public bool isDefaultViewport
	{
		 get { } //Length: 92
	}

	public bool isDitheringEnabled
	{
		 get { } //Length: 92
	}

	public bool isHdrEnabled
	{
		 get { } //Length: 92
	}

	public bool isHDROutputActive
	{
		 get { } //Length: 92
	}

	public bool isPreviewCamera
	{
		 get { } //Length: 92
	}

	internal bool isRenderPassSupportedCamera
	{
		 get { } //Length: 92
	}

	public bool isSceneViewCamera
	{
		 get { } //Length: 92
	}

	public bool isStopNaNEnabled
	{
		 get { } //Length: 92
	}

	public float maxShadowDistance
	{
		 get { } //Length: 92
	}

	internal int pixelHeight
	{
		 get { } //Length: 92
	}

	internal Rect pixelRect
	{
		 get { } //Length: 92
	}

	internal int pixelWidth
	{
		 get { } //Length: 92
	}

	public bool postProcessEnabled
	{
		 get { } //Length: 92
	}

	public bool postProcessingRequiresDepthTexture
	{
		 get { } //Length: 92
	}

	public ScriptableRenderer renderer
	{
		 get { } //Length: 92
	}

	public float renderScale
	{
		 get { } //Length: 92
	}

	public bool rendersOverlayUI
	{
		 get { } //Length: 92
	}

	public CameraRenderType renderType
	{
		 get { } //Length: 92
	}

	public bool requiresDepthTexture
	{
		 get { } //Length: 92
	}

	public bool requiresOpaqueTexture
	{
		 get { } //Length: 92
	}

	internal bool requireSrgbConversion
	{
		 get { } //Length: 92
	}

	internal bool resetHistory
	{
		 get { } //Length: 92
	}

	public bool resolveFinalTarget
	{
		 get { } //Length: 92
	}

	internal bool resolveToScreen
	{
		 get { } //Length: 92
	}

	internal Vector4 screenCoordScaleBias
	{
		 get { } //Length: 92
	}

	internal Vector4 screenSizeOverride
	{
		 get { } //Length: 92
	}

	internal TaaHistory taaHistory
	{
		 get { } //Length: 92
	}

	internal Settings taaSettings
	{
		 get { } //Length: 92
	}

	public RenderTexture targetTexture
	{
		 get { } //Length: 92
	}

	internal UniversalCameraData universalCameraData
	{
		 get { } //Length: 80
	}

	internal ImageUpscalingFilter upscalingFilter
	{
		 get { } //Length: 92
	}

	internal bool useScreenCoordOverride
	{
		 get { } //Length: 92
	}

	public LayerMask volumeLayerMask
	{
		 get { } //Length: 92
	}

	public Transform volumeTrigger
	{
		 get { } //Length: 92
	}

	public Vector3 worldSpaceCameraPos
	{
		 get { } //Length: 92
	}

	public XRPass xr
	{
		 get { } //Length: 92
		internal set { } //Length: 108
	}

	public bool xrRendering
	{
		 get { } //Length: 92
	}

	internal XRPassUniversal xrUniversal
	{
		 get { } //Length: 92
	}

	internal CameraData(ContextContainer frameData) { }

	public bool get_allowHDROutput() { }

	public AntialiasingMode get_antialiasing() { }

	public AntialiasingQuality get_antialiasingQuality() { }

	internal float get_aspectRatio() { }

	public Color get_backgroundColor() { }

	public Camera get_baseCamera() { }

	public Camera get_camera() { }

	public RenderTextureDescriptor get_cameraTargetDescriptor() { }

	public CameraType get_cameraType() { }

	public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> get_captureActions() { }

	public bool get_clearDepth() { }

	public SortingCriteria get_defaultOpaqueSortFlags() { }

	internal bool get_fsrOverrideSharpness() { }

	internal float get_fsrSharpness() { }

	internal HDRColorBufferPrecision get_hdrColorBufferPrecision() { }

	public ColorGamut get_hdrDisplayColorGamut() { }

	public HDRDisplayInformation get_hdrDisplayInformation() { }

	public UniversalCameraHistory get_historyManager() { }

	internal ImageScalingMode get_imageScalingMode() { }

	public bool get_isAlphaOutputEnabled() { }

	public bool get_isDefaultViewport() { }

	public bool get_isDitheringEnabled() { }

	public bool get_isHdrEnabled() { }

	public bool get_isHDROutputActive() { }

	public bool get_isPreviewCamera() { }

	internal bool get_isRenderPassSupportedCamera() { }

	public bool get_isSceneViewCamera() { }

	public bool get_isStopNaNEnabled() { }

	public float get_maxShadowDistance() { }

	internal int get_pixelHeight() { }

	internal Rect get_pixelRect() { }

	internal int get_pixelWidth() { }

	public bool get_postProcessEnabled() { }

	public bool get_postProcessingRequiresDepthTexture() { }

	public ScriptableRenderer get_renderer() { }

	public float get_renderScale() { }

	public bool get_rendersOverlayUI() { }

	public CameraRenderType get_renderType() { }

	public bool get_requiresDepthTexture() { }

	public bool get_requiresOpaqueTexture() { }

	internal bool get_requireSrgbConversion() { }

	internal bool get_resetHistory() { }

	public bool get_resolveFinalTarget() { }

	internal bool get_resolveToScreen() { }

	internal Vector4 get_screenCoordScaleBias() { }

	internal Vector4 get_screenSizeOverride() { }

	internal TaaHistory get_taaHistory() { }

	internal Settings get_taaSettings() { }

	public RenderTexture get_targetTexture() { }

	internal UniversalCameraData get_universalCameraData() { }

	internal ImageUpscalingFilter get_upscalingFilter() { }

	internal bool get_useScreenCoordOverride() { }

	public LayerMask get_volumeLayerMask() { }

	public Transform get_volumeTrigger() { }

	public Vector3 get_worldSpaceCameraPos() { }

	public XRPass get_xr() { }

	public bool get_xrRendering() { }

	internal XRPassUniversal get_xrUniversal() { }

	internal Matrix4x4 GetGPUProjectionMatrix(bool renderIntoTexture, int viewIndex = null) { }

	public Matrix4x4 GetProjectionMatrix(int viewIndex = null) { }

	internal Matrix4x4 GetProjectionMatrixNoJitter(int viewIndex = null) { }

	public Matrix4x4 GetViewMatrix(int viewIndex = null) { }

	public bool IsHandleYFlipped(RTHandle handle) { }

	public bool IsRenderTargetProjectionMatrixFlipped(RTHandle color, RTHandle depth = null) { }

	internal bool IsTemporalAAEnabled() { }

	internal void PushBuiltinShaderConstantsXR(RasterCommandBuffer cmd, bool renderIntoTexture) { }

	internal void set_xr(XRPass value) { }

	internal void SetViewAndProjectionMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix) { }

	internal void SetViewProjectionAndJitterMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 jitterMatrix) { }

}

