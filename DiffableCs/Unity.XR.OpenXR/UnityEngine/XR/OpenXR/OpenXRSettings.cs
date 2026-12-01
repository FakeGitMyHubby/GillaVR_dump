namespace UnityEngine.XR.OpenXR;

public class OpenXRSettings : ScriptableObject, T
{
	private sealed class <>c__DisplayClass27_0
	{
		public string layerName; //Field offset: 0x10
		public Architecture libraryArchitecture; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal bool <Exists>b__0(ApiLayer layer) { }

	}

	public enum BackendFovationApi : byte
	{
		Legacy = null,
		SRPFoveation = null,
		QuadViews = null,
	}

	public enum ColorSubmissionModeGroup : int
	{
		kRenderTextureFormatGroup8888 = null,
		kRenderTextureFormatGroup1010102_Float = null,
		kRenderTextureFormatGroup16161616_Float = null,
		kRenderTextureFormatGroup565 = null,
		kRenderTextureFormatGroup111110_Float = null,
	}

	public class ColorSubmissionModeList
	{
		public ColorSubmissionModeGroup[] m_List; //Field offset: 0x10

		public ColorSubmissionModeList() { }

	}

	public enum DepthSubmissionMode : int
	{
		None = null,
		Depth16Bit = null,
		Depth24Bit = null,
	}

	public enum LatencyOptimization : int
	{
		PrioritizeRendering = null,
		PrioritizeInputPolling = null,
	}

	public enum MultiviewRenderRegionsOptimizationMode : byte
	{
		None = null,
		FinalPass = null,
		AllPasses = null,
	}

	public enum RenderMode : int
	{
		MultiPass = null,
		SinglePassInstanced = null,
	}

	public enum SpaceWarpMotionVectorTextureFormat : int
	{
		RGBA16f = null,
		RG16f = null,
	}

	public static readonly ColorSubmissionModeGroup kDefaultColorMode; //Field offset: 0x0
	private const string LibraryName = null; //Field offset: 0x0
	private static OpenXRSettings s_RuntimeInstance; //Field offset: 0x8
	internal OpenXRFeature[] features; //Field offset: 0x18
	internal string customLoaderName; //Field offset: 0x20
	private string m_eyeTrackingQuestPermissionsToRequest; //Field offset: 0x28
	private string m_eyeTrackingAndroidXRPermissionsToRequest; //Field offset: 0x30
	private RenderMode m_renderMode; //Field offset: 0x38
	private LatencyOptimization m_latencyOptimization; //Field offset: 0x3C
	private bool m_autoColorSubmissionMode; //Field offset: 0x40
	private ColorSubmissionModeList m_colorSubmissionModes; //Field offset: 0x48
	private DepthSubmissionMode m_depthSubmissionMode; //Field offset: 0x50
	private SpaceWarpMotionVectorTextureFormat m_spacewarpMotionVectorTextureFormat; //Field offset: 0x54
	private bool m_optimizeBufferDiscards; //Field offset: 0x58
	private bool m_symmetricProjection; //Field offset: 0x59
	private bool m_optimizeMultiviewRenderRegions; //Field offset: 0x5A
	private MultiviewRenderRegionsOptimizationMode m_multiviewRenderRegionsOptimizationMode; //Field offset: 0x5B
	private bool m_hasMigratedMultiviewRenderRegionSetting; //Field offset: 0x5C
	private BackendFovationApi m_foveatedRenderingApi; //Field offset: 0x5D
	private bool m_useOpenXRPredictedTime; //Field offset: 0x5E

	public static OpenXRSettings ActiveBuildTargetInstance
	{
		 get { } //Length: 8
	}

	public static bool AllowRecentering
	{
		 get { } //Length: 4
	}

	public bool autoColorSubmissionMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ColorSubmissionModeGroup[] colorSubmissionModes
	{
		 get { } //Length: 624
		 set { } //Length: 496
	}

	public DepthSubmissionMode depthSubmissionMode
	{
		 get { } //Length: 216
		 set { } //Length: 236
	}

	public int featureCount
	{
		 get { } //Length: 24
	}

	public static float FloorOffset
	{
		 get { } //Length: 4
	}

	public BackendFovationApi foveatedRenderingApi
	{
		 get { } //Length: 216
		 set { } //Length: 236
	}

	public static OpenXRSettings Instance
	{
		 get { } //Length: 8
	}

	public LatencyOptimization latencyOptimization
	{
		 get { } //Length: 216
		 set { } //Length: 8
	}

	public MultiviewRenderRegionsOptimizationMode multiviewRenderRegionsOptimizationMode
	{
		 get { } //Length: 8
		 set { } //Length: 236
	}

	public bool optimizeBufferDiscards
	{
		 get { } //Length: 8
		 set { } //Length: 240
	}

	public bool optimizeMultiviewRenderRegions
	{
		 get { } //Length: 20
		 set { } //Length: 244
	}

	public RenderMode renderMode
	{
		 get { } //Length: 216
		 set { } //Length: 236
	}

	public SpaceWarpMotionVectorTextureFormat spacewarpMotionVectorTextureFormat
	{
		 get { } //Length: 216
		 set { } //Length: 236
	}

	public bool symmetricProjection
	{
		 get { } //Length: 8
		 set { } //Length: 240
	}

	public bool useOpenXRPredictedTime
	{
		 get { } //Length: 216
		 set { } //Length: 240
	}

	public OpenXRSettings() { }

	private void ApplyPermissionSettings() { }

	private void ApplyRenderSettings() { }

	internal void ApplySettings(bool logSettings = null) { }

	private void Awake() { }

	public static OpenXRSettings get_ActiveBuildTargetInstance() { }

	public static bool get_AllowRecentering() { }

	public bool get_autoColorSubmissionMode() { }

	public ColorSubmissionModeGroup[] get_colorSubmissionModes() { }

	public DepthSubmissionMode get_depthSubmissionMode() { }

	public int get_featureCount() { }

	public static float get_FloorOffset() { }

	public BackendFovationApi get_foveatedRenderingApi() { }

	public static OpenXRSettings get_Instance() { }

	public LatencyOptimization get_latencyOptimization() { }

	public MultiviewRenderRegionsOptimizationMode get_multiviewRenderRegionsOptimizationMode() { }

	public bool get_optimizeBufferDiscards() { }

	public bool get_optimizeMultiviewRenderRegions() { }

	public RenderMode get_renderMode() { }

	public SpaceWarpMotionVectorTextureFormat get_spacewarpMotionVectorTextureFormat() { }

	public bool get_symmetricProjection() { }

	public bool get_useOpenXRPredictedTime() { }

	public OpenXRFeature GetFeature(Type featureType) { }

	public T GetFeature() { }

	public OpenXRFeature[] GetFeatures(Type featureType) { }

	public OpenXRFeature[] GetFeatures() { }

	public OpenXRFeature[] GetFeatures() { }

	public int GetFeatures(Type featureType, List<OpenXRFeature> featuresOut) { }

	public int GetFeatures(List<OpenXRFeature> featuresOut) { }

	public int GetFeatures(List<TFeature> featuresOut) { }

	private static OpenXRSettings GetInstance(bool useActiveBuildTarget) { }

	private static bool Internal_GetAllowRecentering() { }

	private static int Internal_GetColorSubmissionModes(out int[] colorSubmissionMode, int arraySize) { }

	private static DepthSubmissionMode Internal_GetDepthSubmissionMode() { }

	private static float Internal_GetFloorOffset() { }

	private static bool Internal_GetIsUsingLegacyXRDisplay() { }

	private static LatencyOptimization Internal_GetLatencyOptimization() { }

	private static RenderMode Internal_GetRenderMode() { }

	private static SpaceWarpMotionVectorTextureFormat Internal_GetSpaceWarpMotionVectorTextureFormat() { }

	internal static BackendFovationApi Internal_GetUsedFoveatedRenderingApi() { }

	private static bool Internal_GetUseOpenXRPredictedTime() { }

	private static void Internal_RegenerateTrackingOrigin() { }

	private static void Internal_SetAllowRecentering(bool active, float height) { }

	private static void Internal_SetColorSubmissionMode(ColorSubmissionModeGroup[] colorSubmissionMode) { }

	private static void Internal_SetColorSubmissionModes(int[] colorSubmissionMode, int arraySize) { }

	private static void Internal_SetDepthSubmissionMode(DepthSubmissionMode depthSubmissionMode) { }

	internal static void Internal_SetHasEyeTrackingPermissions(bool value) { }

	private static void Internal_SetLatencyOptimization(LatencyOptimization latencyOptimzation) { }

	private static void Internal_SetMultiviewRenderRegionsOptimizationMode(MultiviewRenderRegionsOptimizationMode mode) { }

	private static void Internal_SetOptimizeBufferDiscards(bool enabled) { }

	private static void Internal_SetRenderMode(RenderMode renderMode) { }

	private static void Internal_SetSpaceWarpMotionVectorTextureFormat(SpaceWarpMotionVectorTextureFormat spaceWarpMotionVectorTextureFormat) { }

	private static void Internal_SetSymmetricProjection(bool enabled) { }

	private static void Internal_SetUsedFoveatedRenderingApi(BackendFovationApi api) { }

	private static void Internal_SetUseOpenXRPredictedTime(bool enabled) { }

	private static bool IsPermissionGranted(string permissionName) { }

	private void LogRendererSettings(ulong diagnosticsSectionHandle) { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	private static void PermissionGrantedCallback(string permissionName) { }

	public static void RefreshRecenterSpace() { }

	public void set_autoColorSubmissionMode(bool value) { }

	public void set_colorSubmissionModes(ColorSubmissionModeGroup[] value) { }

	public void set_depthSubmissionMode(DepthSubmissionMode value) { }

	public void set_foveatedRenderingApi(BackendFovationApi value) { }

	public void set_latencyOptimization(LatencyOptimization value) { }

	public void set_multiviewRenderRegionsOptimizationMode(MultiviewRenderRegionsOptimizationMode value) { }

	public void set_optimizeBufferDiscards(bool value) { }

	public void set_optimizeMultiviewRenderRegions(bool value) { }

	public void set_renderMode(RenderMode value) { }

	public void set_spacewarpMotionVectorTextureFormat(SpaceWarpMotionVectorTextureFormat value) { }

	public void set_symmetricProjection(bool value) { }

	public void set_useOpenXRPredictedTime(bool value) { }

	public static void SetAllowRecentering(bool allowRecentering, float floorOffset = null) { }

}

