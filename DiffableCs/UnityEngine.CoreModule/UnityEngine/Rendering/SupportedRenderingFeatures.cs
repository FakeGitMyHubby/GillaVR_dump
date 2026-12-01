namespace UnityEngine.Rendering;

public class SupportedRenderingFeatures
{
	public struct <m_CullingPlanes>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public enum ReflectionProbeModes : int
	{
		None = null,
		Rotation = null,
	}

	private static SupportedRenderingFeatures s_Active; //Field offset: 0x0
	private ReflectionProbeModes <reflectionProbeModes>k__BackingField; //Field offset: 0x10
	private LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField; //Field offset: 0x14
	private LightmapMixedBakeModes <mixedLightingModes>k__BackingField; //Field offset: 0x18
	private LightmapBakeType <lightmapBakeTypes>k__BackingField; //Field offset: 0x1C
	private LightmapsMode <lightmapsModes>k__BackingField; //Field offset: 0x20
	private bool <enlighten>k__BackingField; //Field offset: 0x24
	private bool <skyOcclusion>k__BackingField; //Field offset: 0x25
	private bool <lightProbeProxyVolumes>k__BackingField; //Field offset: 0x26
	private bool <motionVectors>k__BackingField; //Field offset: 0x27
	private bool <receiveShadows>k__BackingField; //Field offset: 0x28
	private bool <reflectionProbes>k__BackingField; //Field offset: 0x29
	private bool <reflectionProbesBlendDistance>k__BackingField; //Field offset: 0x2A
	private bool <rendersUIOverlay>k__BackingField; //Field offset: 0x2B
	private bool <editableMaterialRenderQueue>k__BackingField; //Field offset: 0x2C
	private bool <rendererProbes>k__BackingField; //Field offset: 0x2D
	private bool <particleSystemInstancing>k__BackingField; //Field offset: 0x2E
	private bool <ambientProbeBaking>k__BackingField; //Field offset: 0x2F
	private bool <defaultReflectionProbeBaking>k__BackingField; //Field offset: 0x30
	private bool <overridesLightProbeSystem>k__BackingField; //Field offset: 0x31
	private bool <supportsHDR>k__BackingField; //Field offset: 0x32
	private string <overridesLightProbeSystemWarningMessage>k__BackingField; //Field offset: 0x38

	public static SupportedRenderingFeatures active
	{
		 get { } //Length: 176
		 set { } //Length: 104
	}

	public bool ambientProbeBaking
	{
		 get { } //Length: 8
	}

	public LightmapMixedBakeModes defaultMixedLightingModes
	{
		 get { } //Length: 8
	}

	public bool defaultReflectionProbeBaking
	{
		 get { } //Length: 8
	}

	public bool enlighten
	{
		 get { } //Length: 8
	}

	public LightmapBakeType lightmapBakeTypes
	{
		 get { } //Length: 8
	}

	public LightmapsMode lightmapsModes
	{
		 get { } //Length: 8
	}

	public LightmapMixedBakeModes mixedLightingModes
	{
		 get { } //Length: 8
	}

	public bool overridesLightProbeSystem
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReflectionProbeModes reflectionProbeModes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool rendersUIOverlay
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool skyOcclusion
	{
		 set { } //Length: 8
	}

	public bool supportsHDR
	{
		 set { } //Length: 8
	}

	private static SupportedRenderingFeatures() { }

	public SupportedRenderingFeatures() { }

	internal static void FallbackLightmapperByRef(nint lightmapperPtr) { }

	internal static void FallbackMixedLightingModeByRef(nint fallbackModePtr) { }

	public static SupportedRenderingFeatures get_active() { }

	public bool get_ambientProbeBaking() { }

	public LightmapMixedBakeModes get_defaultMixedLightingModes() { }

	public bool get_defaultReflectionProbeBaking() { }

	public bool get_enlighten() { }

	public LightmapBakeType get_lightmapBakeTypes() { }

	public LightmapsMode get_lightmapsModes() { }

	public LightmapMixedBakeModes get_mixedLightingModes() { }

	public bool get_overridesLightProbeSystem() { }

	public ReflectionProbeModes get_reflectionProbeModes() { }

	public bool get_rendersUIOverlay() { }

	internal static void IsAmbientProbeBakingSupported(nint isSupportedPtr) { }

	internal static void IsDefaultReflectionProbeBakingSupported(nint isSupportedPtr) { }

	internal static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType) { }

	internal static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, nint isSupportedPtr) { }

	internal static void IsLightmapperSupportedByRef(int lightmapper, nint isSupportedPtr) { }

	internal static void IsLightmapsModeSupportedByRef(LightmapsMode mode, nint isSupportedPtr) { }

	internal static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode) { }

	internal static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, nint isSupportedPtr) { }

	internal static void IsRotatingReflectionProbesSupported(nint isSupportedPtr) { }

	internal static void IsUIOverlayRenderedBySRP(nint isSupportedPtr) { }

	internal static void OverridesLightProbeSystem(nint overridesPtr) { }

	public static void set_active(SupportedRenderingFeatures value) { }

	public void set_overridesLightProbeSystem(bool value) { }

	public void set_reflectionProbeModes(ReflectionProbeModes value) { }

	public void set_rendersUIOverlay(bool value) { }

	public void set_skyOcclusion(bool value) { }

	public void set_supportsHDR(bool value) { }

}

