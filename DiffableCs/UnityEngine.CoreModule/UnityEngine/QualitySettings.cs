namespace UnityEngine;

[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[StaticAccessor("GetQualitySettings()", 0)]
public sealed class QualitySettings : Object
{
	internal struct LightProbesQueryDisposeJob : T
	{
		internal LightProbesQueryDispose Data; //Field offset: 0x0

		public void Execute() { }

	}

	private static QualityLevelRemovalScope s_RemovalScope; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<int, int, int> activeQualityLevelIndexChanged; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<int, int> activeQualityLevelChanged; //Field offset: 0x10

	public static ColorSpace activeColorSpace
	{
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", 0)]
		 get { } //Length: 40
	}

	public static int antiAliasing
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static bool billboardsFaceCameraPosition
	{
		 get { } //Length: 40
	}

	public static int count
	{
		[NativeName("GetQualitySettingsCount")]
		 get { } //Length: 40
	}

	public static bool enableLODCrossFade
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	[NativeName("RenderPipeline")]
	private static ScriptableObject INTERNAL_renderPipeline
	{
		 get { } //Length: 96
		 set { } //Length: 124
	}

	[NativeProperty("LODBias")]
	public static float lodBias
	{
		 get { } //Length: 40
	}

	public static int maximumLODLevel
	{
		 get { } //Length: 40
	}

	[NativeProperty("MeshLODThreshold")]
	public static float meshLodThreshold
	{
		 get { } //Length: 40
	}

	public static RenderPipelineAsset renderPipeline
	{
		 get { } //Length: 112
		 set { } //Length: 96
	}

	[NativeProperty("ShadowmaskMode")]
	public static ShadowmaskMode shadowmaskMode
	{
		 get { } //Length: 40
	}

	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", 0)]
	public static ColorSpace get_activeColorSpace() { }

	public static int get_antiAliasing() { }

	public static bool get_billboardsFaceCameraPosition() { }

	[NativeName("GetQualitySettingsCount")]
	public static int get_count() { }

	public static bool get_enableLODCrossFade() { }

	private static ScriptableObject get_INTERNAL_renderPipeline() { }

	private static nint get_INTERNAL_renderPipeline_Injected() { }

	public static float get_lodBias() { }

	public static int get_maximumLODLevel() { }

	public static float get_meshLodThreshold() { }

	public static RenderPipelineAsset get_renderPipeline() { }

	public static ShadowmaskMode get_shadowmaskMode() { }

	[RequiredByNativeCode]
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel) { }

	public static void set_antiAliasing(int value) { }

	public static void set_enableLODCrossFade(bool value) { }

	private static void set_INTERNAL_renderPipeline(ScriptableObject value) { }

	private static void set_INTERNAL_renderPipeline_Injected(nint value) { }

	public static void set_renderPipeline(RenderPipelineAsset value) { }

}

