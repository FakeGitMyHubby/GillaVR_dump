namespace Liv.Lck;

public class LckHeadsetCamera : MonoBehaviour, IComparable<GPUComponentSet>
{
	private const int Texture2DBlitPassIndex = null; //Field offset: 0x0
	private const int TextureArrayBlitPassIndex = null; //Field offset: 0x0
	internal static readonly List<LckHeadsetCamera> _activeInstances; //Field offset: 0x0
	private const string CmdBufferName = null; //Field offset: 0x0
	private static readonly int SliceIndexId; //Field offset: 0x8
	private static readonly int ScaleOffsetId; //Field offset: 0xC
	private static readonly int SourceScaleOffsetId; //Field offset: 0x10
	private static readonly int BlitScaleBiasId; //Field offset: 0x14
	private static readonly int BlitTextureId; //Field offset: 0x18
	private static readonly int FlipYId; //Field offset: 0x1C
	[SerializeField]
	private string _cameraId; //Field offset: 0x20
	[SerializeField]
	private Camera _xrCamera; //Field offset: 0x28
	[SerializeField]
	private EyeSelection _eye; //Field offset: 0x30
	[SerializeField]
	private HeadsetCropMode _cropMode; //Field offset: 0x34
	[SerializeField]
	private Material _blitMaterial; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private RenderTexture <ActiveTargetTexture>k__BackingField; //Field offset: 0x48
	private RenderTexture _intermediateRT; //Field offset: 0x50
	private bool _useTextureArray; //Field offset: 0x58
	private bool _useSRP; //Field offset: 0x59
	private bool _isMultiPass; //Field offset: 0x5A
	private bool _isTextureArrayStereo; //Field offset: 0x5B
	private bool _isDoubleWideStereo; //Field offset: 0x5C
	private bool _stereoModeDetected; //Field offset: 0x5D
	private bool _captureInitialized; //Field offset: 0x5E
	private Camera _resolvedCamera; //Field offset: 0x60
	private int _lastRenderFeatureCaptureFrame; //Field offset: 0x68
	private CommandBuffer _cmd; //Field offset: 0x70
	private Material _materialInstance; //Field offset: 0x78
	private int _cachedSrcW; //Field offset: 0x80
	private int _cachedSrcH; //Field offset: 0x84
	private int _cachedDstW; //Field offset: 0x88
	private int _cachedDstH; //Field offset: 0x8C
	private HeadsetCropMode _cachedCropMode; //Field offset: 0x90

	internal RenderTexture ActiveTargetTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string CameraId
	{
		 get { } //Length: 8
	}

	public HeadsetCropMode CropMode
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public EyeSelection Eye
	{
		 get { } //Length: 8
		 set { } //Length: 220
	}

	internal bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal Material MaterialInstance
	{
		 get { } //Length: 8
	}

	internal bool UseTexture2DBlit
	{
		 get { } //Length: 132
	}

	internal bool UseTextureArrayBlit
	{
		 get { } //Length: 40
	}

	private static LckHeadsetCamera() { }

	public LckHeadsetCamera() { }

	public void ActivateCamera(RenderTexture renderTexture) { }

	private void Awake() { }

	private Vector4 ComputeScaleOffset(int srcW, int srcH) { }

	public void DeactivateCamera() { }

	private void DetectStereoModeIfNeeded() { }

	[CompilerGenerated]
	internal RenderTexture get_ActiveTargetTexture() { }

	public string get_CameraId() { }

	public HeadsetCropMode get_CropMode() { }

	public EyeSelection get_Eye() { }

	[CompilerGenerated]
	internal bool get_IsActive() { }

	internal Material get_MaterialInstance() { }

	internal bool get_UseTexture2DBlit() { }

	internal bool get_UseTextureArrayBlit() { }

	public Camera GetCameraComponent() { }

	private void InitializeCapture() { }

	private void InvalidateScaleOffsetCache() { }

	internal bool IsTargetCamera(Camera cam) { }

	internal static bool IsTextureArrayStereoMode(StereoRenderingMode stereoRenderingMode) { }

	internal void MarkCapturedByRenderFeature() { }

	private void OnDestroy() { }

	private void OnEndCameraRendering(ScriptableRenderContext context, Camera cam) { }

	private void OnPostRenderBuiltIn(Camera cam) { }

	internal void PopulateCommandBuffer(CommandBuffer cmd, Camera cam) { }

	private void PrepareIntermediateRT(Camera cam) { }

	private void ReleaseIntermediateRT() { }

	[CompilerGenerated]
	private void set_ActiveTargetTexture(RenderTexture value) { }

	public void set_CropMode(HeadsetCropMode value) { }

	public void set_Eye(EyeSelection value) { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	internal bool ShouldCaptureEye(Camera cam) { }

	internal void UpdateBlitScaleBias(Vector4 blitScaleBias) { }

	internal void UpdateMaterialForCapture(Camera cam, bool isSourceNativeOrientation) { }

	internal void UpdateMaterialForCapture(Camera cam) { }

	internal void UpdateMaterialForCaptureWithExplicitFlip(Camera cam, bool flipY) { }

	private void UpdateMaterialScaleOffsetForCapture(Camera cam) { }

	private void UpdateScaleOffsetIfNeeded(int srcW, int srcH) { }

	private void UpdateSourceScaleOffset() { }

}

