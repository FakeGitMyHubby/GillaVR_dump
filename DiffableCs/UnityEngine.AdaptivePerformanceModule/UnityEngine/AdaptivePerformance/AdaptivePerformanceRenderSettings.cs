namespace UnityEngine.AdaptivePerformance;

public static class AdaptivePerformanceRenderSettings
{
	private static float s_MaxShadowDistanceMultiplier; //Field offset: 0x0
	private static float s_ShadowResolutionMultiplier; //Field offset: 0x4
	private static float s_RenderScaleMultiplier; //Field offset: 0x8
	private static float s_DecalsMaxDistance; //Field offset: 0xC
	[CompilerGenerated]
	private static int <MainLightShadowCascadesCountBias>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static int <ShadowQualityBias>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private static float <LutBias>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static int <AntiAliasingQualityBias>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private static bool <SkipDynamicBatching>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static bool <SkipFrontToBackSorting>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private static bool <SkipTransparentObjects>k__BackingField; //Field offset: 0x22

	public static int AntiAliasingQualityBias
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static float DecalsDrawDistance
	{
		 get { } //Length: 88
	}

	public static float LutBias
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static int MainLightShadowCascadesCountBias
	{
		[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 88
	}

	[Obsolete("SkipDynamicBatching is deprecated and will be removed in a future release. #from(6000.5)", False)]
	public static bool SkipDynamicBatching
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static bool SkipFrontToBackSorting
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static bool SkipTransparentObjects
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static AdaptivePerformanceRenderSettings() { }

	[CompilerGenerated]
	public static int get_AntiAliasingQualityBias() { }

	public static float get_DecalsDrawDistance() { }

	[CompilerGenerated]
	public static float get_LutBias() { }

	[CompilerGenerated]
	public static int get_MainLightShadowCascadesCountBias() { }

	public static float get_MainLightShadowmapResolutionMultiplier() { }

	public static float get_MaxShadowDistanceMultiplier() { }

	public static float get_RenderScaleMultiplier() { }

	[CompilerGenerated]
	public static int get_ShadowQualityBias() { }

	[CompilerGenerated]
	public static bool get_SkipDynamicBatching() { }

	[CompilerGenerated]
	public static bool get_SkipFrontToBackSorting() { }

	[CompilerGenerated]
	public static bool get_SkipTransparentObjects() { }

}

