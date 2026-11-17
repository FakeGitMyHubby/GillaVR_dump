namespace UnityEngine.Rendering;

public sealed class LensFlareCommonSRP
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public LensFlareComponentSRP newData; //Field offset: 0x10

		public <>c__DisplayClass56_0() { }

		internal bool <AddData>b__0(LensFlareCompInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public LensFlareComponentSRP data; //Field offset: 0x10

		public <>c__DisplayClass57_0() { }

		internal bool <RemoveData>b__0(LensFlareCompInfo x) { }

	}

	internal class LensFlareCompInfo
	{
		internal int index; //Field offset: 0x10
		internal LensFlareComponentSRP comp; //Field offset: 0x18

		internal LensFlareCompInfo(int idx, LensFlareComponentSRP cmp) { }

	}

	[MovedFrom(False, "UnityEngine.Rendering", "Unity.RenderPipelines.Core.Runtime", "ProbeVolumeBakingSet.StreamableAsset.StreamableCellDesc")]
	public struct StreamableCellDesc
	{
		public int offset; //Field offset: 0x0
		public int elementCount; //Field offset: 0x4

	}

	private static LensFlareCommonSRP m_Instance; //Field offset: 0x0
	private static readonly object m_Padlock; //Field offset: 0x8
	private static List<LensFlareCompInfo> m_Data; //Field offset: 0x10
	private static List<int> m_AvailableIndicies; //Field offset: 0x18
	public static int maxLensFlareWithOcclusion; //Field offset: 0x20
	public static int maxLensFlareWithOcclusionTemporalSample; //Field offset: 0x24
	public static int mergeNeeded; //Field offset: 0x28
	public static RTHandle occlusionRT; //Field offset: 0x30
	private static int frameIdx; //Field offset: 0x38
	internal static readonly int _FlareOcclusionPermutation; //Field offset: 0x3C
	internal static readonly int _FlareOcclusionRemapTex; //Field offset: 0x40
	internal static readonly int _FlareOcclusionTex; //Field offset: 0x44
	internal static readonly int _FlareOcclusionIndex; //Field offset: 0x48
	internal static readonly int _FlareCloudOpacity; //Field offset: 0x4C
	internal static readonly int _FlareSunOcclusionTex; //Field offset: 0x50
	internal static readonly int _FlareTex; //Field offset: 0x54
	internal static readonly int _FlareColorValue; //Field offset: 0x58
	internal static readonly int _FlareData0; //Field offset: 0x5C
	internal static readonly int _FlareData1; //Field offset: 0x60
	internal static readonly int _FlareData2; //Field offset: 0x64
	internal static readonly int _FlareData3; //Field offset: 0x68
	internal static readonly int _FlareData4; //Field offset: 0x6C
	internal static readonly int _FlareData5; //Field offset: 0x70
	internal static readonly int _FlareData6; //Field offset: 0x74
	internal static readonly int _FlareRadialTint; //Field offset: 0x78
	internal static readonly int _ViewId; //Field offset: 0x7C
	internal static readonly int _LensFlareScreenSpaceBloomMipTexture; //Field offset: 0x80
	internal static readonly int _LensFlareScreenSpaceResultTexture; //Field offset: 0x84
	internal static readonly int _LensFlareScreenSpaceSpectralLut; //Field offset: 0x88
	internal static readonly int _LensFlareScreenSpaceStreakTex; //Field offset: 0x8C
	internal static readonly int _LensFlareScreenSpaceMipLevel; //Field offset: 0x90
	internal static readonly int _LensFlareScreenSpaceTintColor; //Field offset: 0x94
	internal static readonly int _LensFlareScreenSpaceParams1; //Field offset: 0x98
	internal static readonly int _LensFlareScreenSpaceParams2; //Field offset: 0x9C
	internal static readonly int _LensFlareScreenSpaceParams3; //Field offset: 0xA0
	internal static readonly int _LensFlareScreenSpaceParams4; //Field offset: 0xA4
	internal static readonly int _LensFlareScreenSpaceParams5; //Field offset: 0xA8
	private static readonly bool s_SupportsLensFlare16bitsFormat; //Field offset: 0xAC
	private static readonly bool s_SupportsLensFlare32bitsFormat; //Field offset: 0xAD
	private static readonly bool s_SupportsLensFlare16bitsFormatWithLoadStore; //Field offset: 0xAE
	private static readonly bool s_SupportsLensFlare32bitsFormatWithLoadStore; //Field offset: 0xAF

	private List<LensFlareCompInfo> Data
	{
		 get { } //Length: 88
	}

	public static LensFlareCommonSRP Instance
	{
		 get { } //Length: 444
	}

	private static bool requireOcclusionRTRandomWrite
	{
		 get { } //Length: 96
	}

	private static LensFlareCommonSRP() { }

	private LensFlareCommonSRP() { }

	[CompilerGenerated]
	internal static Vector2 <ProcessLensFlareSRPElementsSingle>g__ComputeLocalSize|80_0(Vector2 rayOff, Vector2 rayOff0, Vector2 curSize, AnimationCurve distortionCurve, ref <>c__DisplayClass80_0 unnamed_param_4) { }

	[CompilerGenerated]
	internal static float <ProcessLensFlareSRPElementsSingle>g__RandomRange|80_1(float min, float max) { }

	[CompilerGenerated]
	internal static float <ShapeAttenuationAreaTubeLight>g__DiffLineIntegral|63_2(Vector3 p1, Vector3 p2) { }

	[CompilerGenerated]
	internal static float <ShapeAttenuationAreaTubeLight>g__Fpo|63_0(float d, float l) { }

	[CompilerGenerated]
	internal static float <ShapeAttenuationAreaTubeLight>g__Fwt|63_1(float d, float l) { }

	public void AddData(LensFlareComponentSRP newData) { }

	private static Vector2 CalcCropExtents(float actualWidth, float actualHeight, float fieldOfView, float d) { }

	private static Vector2 CalcViewExtents(float actualWidth, float actualHeight, float fieldOfView) { }

	private static bool CheckOcclusionBasedOnDeviceType() { }

	public static void ComputeOcclusion(Material lensFlareShader, Camera cam, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture) { }

	public static void ComputeOcclusion(Material lensFlareShader, Camera cam, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, UnsafeCommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture) { }

	public static void Dispose() { }

	private static bool DoComponent(bool occlusionOnly, LensFlareCompInfo info, Camera cam, Vector3 cameraPositionWS, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Matrix4x4 viewProjMatrix, CommandBuffer cmd, out Vector3 flarePosWS, out Vector3 flarePosViewport, out Vector2 flarePosScreen, out Vector3 camToFlare, out Light light, out bool isDirLight, out float flareIntensity, out float distanceAttenuation) { }

	public static void DoLensFlareDataDrivenCommon(Material lensFlareShader, Camera cam, Rect viewport, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, float> GetLensFlareLightAttenuation, bool debugView) { }

	public static void DoLensFlareDataDrivenCommon(Material lensFlareShader, Camera cam, Rect viewport, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, UnsafeCommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, float> GetLensFlareLightAttenuation, bool debugView) { }

	public static void DoLensFlareScreenSpaceCommon(Material lensFlareShader, Camera cam, float actualWidth, float actualHeight, Color tintColor, Texture originalBloomTexture, Texture bloomMipTexture, Texture spectralLut, Texture streakTextureTmp, Texture streakTextureTmp2, Vector4 parameters1, Vector4 parameters2, Vector4 parameters3, Vector4 parameters4, Vector4 parameters5, CommandBuffer cmd, RTHandle result, bool debugView) { }

	public static void DoLensFlareScreenSpaceCommon(Material lensFlareShader, Camera cam, float actualWidth, float actualHeight, Color tintColor, Texture originalBloomTexture, Texture bloomMipTexture, Texture spectralLut, Texture streakTextureTmp, Texture streakTextureTmp2, Vector4 parameters1, Vector4 parameters2, Vector4 parameters3, Vector4 parameters4, Vector4 parameters5, UnsafeCommandBuffer cmd, RTHandle result, bool debugView) { }

	private static Vector2 DoPaniniProjection(Vector2 screenPos, float actualWidth, float actualHeight, float fieldOfView, float paniniProjectionCropToFit, float paniniProjectionDistance) { }

	private static bool ForceSingleElement(LensFlareDataElementSRP element) { }

	private List<LensFlareCompInfo> get_Data() { }

	public static LensFlareCommonSRP get_Instance() { }

	private static bool get_requireOcclusionRTRandomWrite() { }

	[Obsolete("This is now deprecated as a public API. Call ComputeOcclusion() or DoLensFlareDataDrivenCommon() instead. #from(6000.3)")]
	public static Vector4 GetFlareData0(Vector2 screenPos, Vector2 translationScale, Vector2 rayOff0, Vector2 vLocalScreenRatio, float angleDeg, float position, float angularOffset, Vector2 positionOffset, bool autoRotate) { }

	private static Vector2 GetLensFlareRayOffset(Vector2 screenPos, float position, float globalCos0, float globalSin0) { }

	private int GetNextAvailableIndex() { }

	private static GraphicsFormat GetOcclusionRTFormat() { }

	public static void Initialize() { }

	private static Vector4 InternalGetFlareData0(Vector2 screenPos, Vector2 translationScale, Vector2 rayOff0, Vector2 vLocalScreenRatio, float angleDeg, float position, float angularOffset, Vector2 positionOffset, bool autoRotate) { }

	public static bool IsCloudLayerOpacityNeeded(Camera cam) { }

	public bool IsEmpty() { }

	private static bool IsLensFlareSRPHidden(Camera cam, LensFlareComponentSRP comp, LensFlareDataSRP data) { }

	public static bool IsOcclusionRTCompatible() { }

	private static Vector2 Panini_Generic_Inv(Vector2 projPos, float d) { }

	private static bool PreDrawSetup(bool occlusionOnly, bool clearRenderTarget, RenderTargetIdentifier rt, Camera cam, XRPass xr, int xrIndex, CommandBuffer cmd) { }

	private static void ProcessLensFlareSRPElements(ref LensFlareDataElementSRP[] elements, CommandBuffer cmd, Color globalColorModulation, Light light, float compIntensity, float scale, Material lensFlareShader, Vector2 screenPos, bool compAllowOffScreen, float aspect, Vector4 flareData6, bool preview, int depth) { }

	public static void ProcessLensFlareSRPElementsSingle(LensFlareDataElementSRP element, CommandBuffer cmd, Color globalColorModulation, Light light, float compIntensity, float scale, Material lensFlareShader, Vector2 screenPos, bool compAllowOffScreen, Vector2 vScreenRatio, Vector3 flareData1, bool preview, int depth) { }

	public void RemoveData(LensFlareComponentSRP data) { }

	private static float ShapeAttenuateForwardLight(Vector3 forward, Vector3 wo) { }

	public static float ShapeAttenuationAreaDiscLight(Vector3 forward, Vector3 wo) { }

	public static float ShapeAttenuationAreaRectangleLight(Vector3 forward, Vector3 wo) { }

	public static float ShapeAttenuationAreaTubeLight(Vector3 lightPositionWS, Vector3 lightSide, float lightWidth, Camera cam) { }

	public static float ShapeAttenuationDirLight(Vector3 forward, Vector3 wo) { }

	public static float ShapeAttenuationPointLight() { }

	public static float ShapeAttenuationSpotBoxLight(Vector3 forward, Vector3 wo) { }

	public static float ShapeAttenuationSpotConeLight(Vector3 forward, Vector3 wo, float spotAngle, float innerSpotPercent01) { }

	public static float ShapeAttenuationSpotPyramidLight(Vector3 forward, Vector3 wo) { }

	private static Vector3 WorldToViewport(Camera camera, bool isLocalLight, bool isCameraRelative, Matrix4x4 viewProjMatrix, Vector3 positionWS) { }

	private static Vector3 WorldToViewportDistance(Camera cam, Vector3 positionWS, bool isPerspective) { }

	private static Vector3 WorldToViewportLocal(bool isCameraRelative, Matrix4x4 viewProjMatrix, Vector3 cameraPosWS, Vector3 positionWS, bool isPerspective) { }

}

