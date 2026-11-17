namespace UnityEngine.XR.OpenXR.Features;

public class AutomaticDynamicResolutionFeature : OpenXRFeature
{
	public const float minResolutionScalarLimit = null; //Field offset: 0x0
	public const float maxResolutionScalarLimit = null; //Field offset: 0x0
	internal const string k_UIName = null; //Field offset: 0x0
	internal const string k_OpenXRRequestedExtensions = null; //Field offset: 0x0
	internal const string k_DynamicResolutionFeatureId = null; //Field offset: 0x0
	internal const float k_InitialMinResolutionScalar = null; //Field offset: 0x0
	internal const float k_InitialMaxResolutionScalar = null; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <usingSuggestedResolutionScale>k__BackingField; //Field offset: 0x0
	private const string k_Library = null; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Select the minimum resolution scalar.")]
	internal float m_MinResolutionScalar; //Field offset: 0x6C
	[SerializeField]
	[Tooltip("Select the maximum resolution scalar.")]
	internal float m_MaxResolutionScalar; //Field offset: 0x70

	public float maxResolutionScalar
	{
		 get { } //Length: 8
		private set { } //Length: 228
	}

	public float minResolutionScalar
	{
		 get { } //Length: 8
		private set { } //Length: 228
	}

	public static bool usingSuggestedResolutionScale
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static AutomaticDynamicResolutionFeature() { }

	public AutomaticDynamicResolutionFeature() { }

	public float get_maxResolutionScalar() { }

	public float get_minResolutionScalar() { }

	[CompilerGenerated]
	public static bool get_usingSuggestedResolutionScale() { }

	private static bool Internal_IsAutomaticDynamicResolutionScalingSupported() { }

	private static void Internal_SetMinMaxScalerResolution(float min, float max) { }

	private static void Internal_SetUsingSuggestedResolutionScale(bool usingSuggestedScale) { }

	public static bool IsAutomaticDynamicResolutionScalingSupported() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	private void set_maxResolutionScalar(float value) { }

	private void set_minResolutionScalar(float value) { }

	[CompilerGenerated]
	private static void set_usingSuggestedResolutionScale(bool value) { }

	public static void SetUsingSuggestedResolutionScale(bool usingSuggestedScale) { }

}

