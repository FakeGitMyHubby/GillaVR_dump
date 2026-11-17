namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/GraphicsSettings.h")]
[StaticAccessor("GetGraphicsSettings()", 0)]
public sealed class GraphicsSettings : Object
{
	private static Lazy<RenderPipelineGlobalSettings> s_CurrentRenderPipelineGlobalSettings; //Field offset: 0x0

	public static RenderPipelineAsset currentRenderPipeline
	{
		 get { } //Length: 156
	}

	public static Type currentRenderPipelineAssetType
	{
		 get { } //Length: 128
	}

	public static RenderPipelineAsset defaultRenderPipeline
	{
		 get { } //Length: 156
		 set { } //Length: 92
	}

	[NativeName("CurrentRenderPipeline")]
	private static ScriptableObject INTERNAL_currentRenderPipeline
	{
		 get { } //Length: 132
	}

	[NativeName("DefaultRenderPipeline")]
	private static ScriptableObject INTERNAL_defaultRenderPipeline
	{
		 get { } //Length: 132
		 set { } //Length: 160
	}

	public static bool isScriptableRenderPipelineEnabled
	{
		 get { } //Length: 136
	}

	public static bool lightsUseColorTemperature
	{
		 set { } //Length: 60
	}

	public static bool lightsUseLinearIntensity
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static bool useScriptableRenderPipelineBatching
	{
		 set { } //Length: 60
	}

	private static GraphicsSettings() { }

	public static RenderPipelineAsset get_currentRenderPipeline() { }

	public static Type get_currentRenderPipelineAssetType() { }

	public static RenderPipelineAsset get_defaultRenderPipeline() { }

	private static ScriptableObject get_INTERNAL_currentRenderPipeline() { }

	private static nint get_INTERNAL_currentRenderPipeline_Injected() { }

	private static ScriptableObject get_INTERNAL_defaultRenderPipeline() { }

	private static nint get_INTERNAL_defaultRenderPipeline_Injected() { }

	public static bool get_isScriptableRenderPipelineEnabled() { }

	public static bool get_lightsUseLinearIntensity() { }

	[RequiredByNativeCode]
	[VisibleToOtherModules]
	internal static Material GetDefaultMaterial(DefaultMaterialType type) { }

	[RequiredByNativeCode]
	[VisibleToOtherModules]
	internal static Shader GetDefaultShader(DefaultShaderType type) { }

	public static T GetRenderPipelineSettings() { }

	public static RenderPipelineGlobalSettings GetSettingsForRenderPipeline() { }

	public static bool HasShaderDefine(GraphicsTier tier, BuiltinShaderDefine defineHash) { }

	public static bool HasShaderDefine(BuiltinShaderDefine defineHash) { }

	private static RenderPipelineGlobalSettings Internal_GetCurrentRenderPipelineGlobalSettings() { }

	[NativeName("GetSettingsForRenderPipeline")]
	private static Object Internal_GetSettingsForRenderPipeline(string renderpipelineName) { }

	private static nint Internal_GetSettingsForRenderPipeline_Injected(ref ManagedSpanWrapper renderpipelineName) { }

	public static void set_defaultRenderPipeline(RenderPipelineAsset value) { }

	private static void set_INTERNAL_defaultRenderPipeline(ScriptableObject value) { }

	private static void set_INTERNAL_defaultRenderPipeline_Injected(nint value) { }

	public static void set_lightsUseColorTemperature(bool value) { }

	public static void set_lightsUseLinearIntensity(bool value) { }

	public static void set_useScriptableRenderPipelineBatching(bool value) { }

	public static bool TryGetCurrentRenderPipelineGlobalSettings(out RenderPipelineGlobalSettings asset) { }

	public static bool TryGetRenderPipelineSettings(out T settings) { }

	internal static void ValidateSetRenderPipelineAsset(RenderPipelineAsset newRenderPipelineAsset) { }

}

