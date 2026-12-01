namespace UnityEngine.AdaptivePerformance;

public static class AdaptivePerformanceRenderSettings
{
	private static float s_MaxShadowDistanceMultiplier; //Field offset: 0x0
	private static float s_ShadowResolutionMultiplier; //Field offset: 0x4
	private static float s_RenderScaleMultiplier; //Field offset: 0x8
	private static float s_DecalsMaxDistance; //Field offset: 0xC
	private static int <MainLightShadowCascadesCountBias>k__BackingField; //Field offset: 0x10
	private static int <ShadowQualityBias>k__BackingField; //Field offset: 0x14
	private static float <LutBias>k__BackingField; //Field offset: 0x18
	private static int <AntiAliasingQualityBias>k__BackingField; //Field offset: 0x1C
	private static bool <SkipDynamicBatching>k__BackingField; //Field offset: 0x20
	private static bool <SkipFrontToBackSorting>k__BackingField; //Field offset: 0x21
	private static bool <SkipTransparentObjects>k__BackingField; //Field offset: 0x22

	public static int AntiAliasingQualityBias
	{
		 get { } //Length: 88
	}

	public static float DecalsDrawDistance
	{
		 get { } //Length: 88
	}

	public static float LutBias
	{
		 get { } //Length: 88
	}

	public static int MainLightShadowCascadesCountBias
	{
		 get { } //Length: 88
	}

	public static float MainLightShadowmapResolutionMultiplier
	{
		 get { } //Length: 88
	}

	public static float MaxShadowDistanceMultiplier
	{
		 get { } //Length: 88
	}

	public static float RenderScaleMultiplier
	{
		 get { } //Length: 88
	}

	public static int ShadowQualityBias
	{
		 get { } //Length: 88
	}

	public static bool SkipDynamicBatching
	{
		 get { } //Length: 88
	}

	public static bool SkipFrontToBackSorting
	{
		 get { } //Length: 88
	}

	public static bool SkipTransparentObjects
	{
		 get { } //Length: 88
	}

	private static AdaptivePerformanceRenderSettings() { }

	public static int get_AntiAliasingQualityBias() { }

	public static float get_DecalsDrawDistance() { }

	public static float get_LutBias() { }

	public static int get_MainLightShadowCascadesCountBias() { }

	public static float get_MainLightShadowmapResolutionMultiplier() { }

	public static float get_MaxShadowDistanceMultiplier() { }

	public static float get_RenderScaleMultiplier() { }

	public static int get_ShadowQualityBias() { }

	public static bool get_SkipDynamicBatching() { }

	public static bool get_SkipFrontToBackSorting() { }

	public static bool get_SkipTransparentObjects() { }

}

