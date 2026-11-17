namespace UnityEngine.Rendering.Universal;

public class UniversalCameraData : ContextItem
{
	private Matrix4x4 m_ViewMatrix; //Field offset: 0x10
	private Matrix4x4 m_ProjectionMatrix; //Field offset: 0x50
	private Matrix4x4 m_JitterMatrix; //Field offset: 0x90
	private bool m_CachedRenderIntoTextureXR; //Field offset: 0xD0
	private bool m_InitBuiltinXRConstants; //Field offset: 0xD1
	public Camera camera; //Field offset: 0xD8
	public int scaledWidth; //Field offset: 0xE0
	public int scaledHeight; //Field offset: 0xE4
	internal UniversalCameraHistory m_HistoryManager; //Field offset: 0xE8
	public CameraRenderType renderType; //Field offset: 0xF0
	public RenderTexture targetTexture; //Field offset: 0xF8
	public RenderTextureDescriptor cameraTargetDescriptor; //Field offset: 0x100
	internal Rect pixelRect; //Field offset: 0x134
	internal bool useScreenCoordOverride; //Field offset: 0x144
	internal Vector4 screenSizeOverride; //Field offset: 0x148
	internal Vector4 screenCoordScaleBias; //Field offset: 0x158
	internal int pixelWidth; //Field offset: 0x168
	internal int pixelHeight; //Field offset: 0x16C
	internal float aspectRatio; //Field offset: 0x170
	public float renderScale; //Field offset: 0x174
	internal ImageScalingMode imageScalingMode; //Field offset: 0x178
	internal ImageUpscalingFilter upscalingFilter; //Field offset: 0x17C
	internal bool fsrOverrideSharpness; //Field offset: 0x180
	internal float fsrSharpness; //Field offset: 0x184
	internal HDRColorBufferPrecision hdrColorBufferPrecision; //Field offset: 0x188
	public bool clearDepth; //Field offset: 0x18C
	public CameraType cameraType; //Field offset: 0x190
	public bool isDefaultViewport; //Field offset: 0x194
	public bool isHdrEnabled; //Field offset: 0x195
	public bool allowHDROutput; //Field offset: 0x196
	public bool isAlphaOutputEnabled; //Field offset: 0x197
	public bool requiresDepthTexture; //Field offset: 0x198
	public bool requiresOpaqueTexture; //Field offset: 0x199
	public bool postProcessingRequiresDepthTexture; //Field offset: 0x19A
	public bool xrRendering; //Field offset: 0x19B
	internal bool useGPUOcclusionCulling; //Field offset: 0x19C
	internal bool stackLastCameraOutputToHDR; //Field offset: 0x19D
	internal bool rendersOffscreenUI; //Field offset: 0x19E
	internal bool blitsOffscreenUICover; //Field offset: 0x19F
	public SortingCriteria defaultOpaqueSortFlags; //Field offset: 0x1A0
	[CompilerGenerated]
	private XRPass <xr>k__BackingField; //Field offset: 0x1A8
	public float maxShadowDistance; //Field offset: 0x1B0
	public bool postProcessEnabled; //Field offset: 0x1B4
	internal bool stackAnyPostProcessingEnabled; //Field offset: 0x1B5
	public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions; //Field offset: 0x1B8
	public LayerMask volumeLayerMask; //Field offset: 0x1C0
	public Transform volumeTrigger; //Field offset: 0x1C8
	public bool isStopNaNEnabled; //Field offset: 0x1D0
	public bool isDitheringEnabled; //Field offset: 0x1D1
	public AntialiasingMode antialiasing; //Field offset: 0x1D4
	public AntialiasingQuality antialiasingQuality; //Field offset: 0x1D8
	public ScriptableRenderer renderer; //Field offset: 0x1E0
	public bool resolveFinalTarget; //Field offset: 0x1E8
	public Vector3 worldSpaceCameraPos; //Field offset: 0x1EC
	public Color backgroundColor; //Field offset: 0x1F8
	internal TaaHistory taaHistory; //Field offset: 0x208
	internal StpHistory stpHistory; //Field offset: 0x210
	internal Settings taaSettings; //Field offset: 0x218
	public Camera baseCamera; //Field offset: 0x238
	internal bool isLastBaseCamera; //Field offset: 0x240

	public ColorGamut hdrDisplayColorGamut
	{
		 get { } //Length: 196
	}

	public HDRDisplayInformation hdrDisplayInformation
	{
		 get { } //Length: 300
	}

	public UniversalCameraHistory historyManager
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isGameCamera
	{
		 get { } //Length: 16
	}

	public bool isHDROutputActive
	{
		 get { } //Length: 176
	}

	public bool isPreviewCamera
	{
		 get { } //Length: 16
	}

	internal bool isRenderPassSupportedCamera
	{
		 get { } //Length: 20
	}

	public bool isSceneViewCamera
	{
		 get { } //Length: 16
	}

	public bool rendersOverlayUI
	{
		 get { } //Length: 124
	}

	internal bool requireSrgbConversion
	{
		 get { } //Length: 436
	}

	internal bool resetHistory
	{
		 get { } //Length: 16
	}

	internal bool resolveToScreen
	{
		 get { } //Length: 168
	}

	public XRPass xr
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	internal XRPassUniversal xrUniversal
	{
		 get { } //Length: 124
	}

	public UniversalCameraData() { }

	public ColorGamut get_hdrDisplayColorGamut() { }

	public HDRDisplayInformation get_hdrDisplayInformation() { }

	public UniversalCameraHistory get_historyManager() { }

	public bool get_isGameCamera() { }

	public bool get_isHDROutputActive() { }

	public bool get_isPreviewCamera() { }

	internal bool get_isRenderPassSupportedCamera() { }

	public bool get_isSceneViewCamera() { }

	public bool get_rendersOverlayUI() { }

	internal bool get_requireSrgbConversion() { }

	internal bool get_resetHistory() { }

	internal bool get_resolveToScreen() { }

	[CompilerGenerated]
	public XRPass get_xr() { }

	internal XRPassUniversal get_xrUniversal() { }

	internal Matrix4x4 GetGPUProjectionMatrix(bool renderIntoTexture, int viewIndex = null) { }

	public Matrix4x4 GetProjectionMatrix(int viewIndex = null) { }

	internal Matrix4x4 GetProjectionMatrixNoJitter(int viewIndex = null) { }

	public Matrix4x4 GetViewMatrix(int viewIndex = null) { }

	public bool IsHandleYFlipped(RTHandle handle) { }

	public bool IsRenderTargetProjectionMatrixFlipped(RTHandle color, RTHandle depth = null) { }

	internal bool IsSTPEnabled() { }

	internal bool IsSTPRequested() { }

	internal bool IsTemporalAAEnabled() { }

	internal bool IsTemporalAARequested() { }

	internal void PushBuiltinShaderConstantsXR(RasterCommandBuffer cmd, bool renderIntoTexture) { }

	public override void Reset() { }

	public void set_historyManager(UniversalCameraHistory value) { }

	[CompilerGenerated]
	internal void set_xr(XRPass value) { }

	internal void SetViewAndProjectionMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix) { }

	internal void SetViewProjectionAndJitterMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, Matrix4x4 jitterMatrix) { }

}

