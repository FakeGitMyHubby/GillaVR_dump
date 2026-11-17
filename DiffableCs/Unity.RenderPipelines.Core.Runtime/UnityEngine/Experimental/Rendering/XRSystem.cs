namespace UnityEngine.Experimental.Rendering;

public static class XRSystem
{
	public struct QuadViewState
	{
		public Vector4 cachedPeripheralVignetteCenter; //Field offset: 0x0

	}

	private static XRLayoutStack s_Layout; //Field offset: 0x0
	private static Func<XRPassCreateInfo, XRPass> s_PassAllocator; //Field offset: 0x8
	private static List<XRDisplaySubsystem> s_DisplayList; //Field offset: 0x10
	private static XRDisplaySubsystem s_Display; //Field offset: 0x18
	private static MSAASamples s_MSAASamples; //Field offset: 0x20
	private static float s_OcclusionMeshScaling; //Field offset: 0x24
	private static bool s_UseVisibilityMesh; //Field offset: 0x28
	private static Material s_OcclusionMeshMaterial; //Field offset: 0x30
	private static Material s_MirrorViewMaterial; //Field offset: 0x38
	private static Action<XRLayout, Camera> s_LayoutOverride; //Field offset: 0x40
	public static readonly XRPass emptyPass; //Field offset: 0x48
	[CompilerGenerated]
	private static bool <singlePassAllowed>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private static FoveatedRenderingCaps <foveatedRenderingCaps>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private static bool <dumpDebugInfo>k__BackingField; //Field offset: 0x58

	public static XRLayout currentLayout
	{
		 get { } //Length: 152
	}

	public static bool displayActive
	{
		 get { } //Length: 148
	}

	public static bool dumpDebugInfo
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 92
	}

	public static bool isHDRDisplayOutputActive
	{
		 get { } //Length: 180
	}

	public static bool singlePassAllowed
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static XRSystem() { }

	[CompilerGenerated]
	internal static void <CreateDefaultLayout>g__AddViewToPass|52_0(XRPass xrPass, XRRenderPass renderPass, int renderParamIndex, ref <>c__DisplayClass52_0 unnamed_param_3) { }

	[CompilerGenerated]
	internal static Vector4 <CreateDefaultLayout>g__ExtractFrustumBoundsFromProjection|52_1(Matrix4x4 proj) { }

	[CompilerGenerated]
	internal static Vector4 <CreateDefaultLayout>g__ExtractViewBounds|52_2(XRRenderPass renderPass, int renderParamIndex, ref <>c__DisplayClass52_0 unnamed_param_2) { }

	private static XRPassCreateInfo BuildPass(XRRenderPass xrRenderPass, ScriptableCullingParameters cullingParameters, XRLayout layout, bool isLastPass, Vector4 uvScales, Vector4 uvOffsets) { }

	private static XRView BuildView(XRRenderPass renderPass, XRRenderParameter renderParameter) { }

	private static bool CanUseSinglePass(Camera camera, XRRenderPass renderPass) { }

	internal static void CreateDefaultLayout(Camera camera, XRLayout layout) { }

	public static void Dispose() { }

	public static void EndLayout() { }

	public static XRLayout get_currentLayout() { }

	public static bool get_displayActive() { }

	[CompilerGenerated]
	public static bool get_dumpDebugInfo() { }

	[CompilerGenerated]
	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	public static bool get_isHDRDisplayOutputActive() { }

	[CompilerGenerated]
	public static bool get_singlePassAllowed() { }

	public static XRDisplaySubsystem GetActiveDisplay() { }

	public static MSAASamples GetDisplayMSAASamples() { }

	public static float GetDynamicResolutionScale() { }

	internal static int GetMirrorViewMode() { }

	internal static float GetOcclusionMeshScale() { }

	public static float GetRenderViewportScale() { }

	internal static bool GetUseVisibilityMesh() { }

	public static void Initialize(Func<XRPassCreateInfo, XRPass> passAllocator, Shader occlusionMeshPS, Shader mirrorViewPS) { }

	public static XRLayout NewLayout() { }

	internal static void ReconfigurePass(XRPass xrPass, Camera camera) { }

	private static void RefreshDeviceInfo() { }

	public static void RenderMirrorView(CommandBuffer cmd, Camera camera) { }

	public static int ScaleTextureHeightForXR(RenderTexture texture) { }

	public static int ScaleTextureWidthForXR(RenderTexture texture) { }

	[CompilerGenerated]
	public static void set_dumpDebugInfo(bool value) { }

	[CompilerGenerated]
	public static void set_foveatedRenderingCaps(FoveatedRenderingCaps value) { }

	[CompilerGenerated]
	public static void set_singlePassAllowed(bool value) { }

	public static void SetDisplayMSAASamples(MSAASamples msaaSamples) { }

	internal static void SetDisplayZRange(float zNear, float zFar) { }

	private static void SetLayoutOverride(Action<XRLayout, Camera> action) { }

	internal static void SetMirrorViewMode(int mirrorBlitMode) { }

	internal static void SetOcclusionMeshScale(float occlusionMeshScale) { }

	public static void SetRenderScale(float renderScale) { }

	internal static void SetUseVisibilityMesh(bool useVisibilityMesh) { }

	private static RenderTextureDescriptor XrRenderTextureDescToUnityRenderTextureDesc(RenderTextureDescriptor xrDesc) { }

	[RuntimeInitializeOnLoadMethod(3)]
	private static void XRSystemInit() { }

}

