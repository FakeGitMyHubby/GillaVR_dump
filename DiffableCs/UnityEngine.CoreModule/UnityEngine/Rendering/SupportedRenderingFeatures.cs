namespace UnityEngine.Rendering;

public class SupportedRenderingFeatures
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <m_CullingPlanes>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[Flags]
	public enum ReflectionProbeModes : int
	{
		None = null,
		Rotation = null,
	}

	private static SupportedRenderingFeatures s_Active; //Field offset: 0x0
	[CompilerGenerated]
	private ReflectionProbeModes <reflectionProbeModes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private LightmapMixedBakeModes <mixedLightingModes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LightmapBakeType <lightmapBakeTypes>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private LightmapsMode <lightmapsModes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <enlighten>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <skyOcclusion>k__BackingField; //Field offset: 0x25
	[CompilerGenerated]
	private bool <lightProbeProxyVolumes>k__BackingField; //Field offset: 0x26
	[CompilerGenerated]
	private bool <motionVectors>k__BackingField; //Field offset: 0x27
	[CompilerGenerated]
	private bool <receiveShadows>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <reflectionProbes>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <reflectionProbesBlendDistance>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <rendersUIOverlay>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private bool <editableMaterialRenderQueue>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <rendererProbes>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private bool <particleSystemInstancing>k__BackingField; //Field offset: 0x2E
	[CompilerGenerated]
	private bool <ambientProbeBaking>k__BackingField; //Field offset: 0x2F
	[CompilerGenerated]
	private bool <defaultReflectionProbeBaking>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <overridesLightProbeSystem>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <supportsHDR>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private string <overridesLightProbeSystemWarningMessage>k__BackingField; //Field offset: 0x38

	public static SupportedRenderingFeatures active
	{
		 get { } //Length: 176
		 set { } //Length: 104
	}

	public bool ambientProbeBaking
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LightmapMixedBakeModes defaultMixedLightingModes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool defaultReflectionProbeBaking
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool enlighten
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LightmapBakeType lightmapBakeTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LightmapsMode lightmapsModes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LightmapMixedBakeModes mixedLightingModes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool overridesLightProbeSystem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ReflectionProbeModes reflectionProbeModes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool rendersUIOverlay
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool skyOcclusion
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool supportsHDR
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static SupportedRenderingFeatures() { }

	public SupportedRenderingFeatures() { }

	[RequiredByNativeCode]
	internal static void FallbackLightmapperByRef(nint lightmapperPtr) { }

	[RequiredByNativeCode]
	internal static void FallbackMixedLightingModeByRef(nint fallbackModePtr) { }

	public static SupportedRenderingFeatures get_active() { }

	[CompilerGenerated]
	public bool get_ambientProbeBaking() { }

	[CompilerGenerated]
	public LightmapMixedBakeModes get_defaultMixedLightingModes() { }

	[CompilerGenerated]
	public bool get_defaultReflectionProbeBaking() { }

	[CompilerGenerated]
	public bool get_enlighten() { }

	[CompilerGenerated]
	public LightmapBakeType get_lightmapBakeTypes() { }

	[CompilerGenerated]
	public LightmapsMode get_lightmapsModes() { }

	[CompilerGenerated]
	public LightmapMixedBakeModes get_mixedLightingModes() { }

	[CompilerGenerated]
	public bool get_overridesLightProbeSystem() { }

	[CompilerGenerated]
	public ReflectionProbeModes get_reflectionProbeModes() { }

	[CompilerGenerated]
	public bool get_rendersUIOverlay() { }

	[RequiredByNativeCode]
	internal static void IsAmbientProbeBakingSupported(nint isSupportedPtr) { }

	[RequiredByNativeCode]
	internal static void IsDefaultReflectionProbeBakingSupported(nint isSupportedPtr) { }

	internal static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType) { }

	[RequiredByNativeCode]
	internal static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, nint isSupportedPtr) { }

	[RequiredByNativeCode]
	internal static void IsLightmapperSupportedByRef(int lightmapper, nint isSupportedPtr) { }

	[RequiredByNativeCode]
	internal static void IsLightmapsModeSupportedByRef(LightmapsMode mode, nint isSupportedPtr) { }

	internal static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode) { }

	[RequiredByNativeCode]
	internal static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, nint isSupportedPtr) { }

	[RequiredByNativeCode]
	internal static void IsRotatingReflectionProbesSupported(nint isSupportedPtr) { }

	[RequiredByNativeCode]
	internal static void IsUIOverlayRenderedBySRP(nint isSupportedPtr) { }

	[RequiredByNativeCode]
	internal static void OverridesLightProbeSystem(nint overridesPtr) { }

	public static void set_active(SupportedRenderingFeatures value) { }

	[CompilerGenerated]
	public void set_overridesLightProbeSystem(bool value) { }

	[CompilerGenerated]
	public void set_reflectionProbeModes(ReflectionProbeModes value) { }

	[CompilerGenerated]
	public void set_rendersUIOverlay(bool value) { }

	[CompilerGenerated]
	public void set_skyOcclusion(bool value) { }

	[CompilerGenerated]
	public void set_supportsHDR(bool value) { }

}

