namespace Liv.Lck.Rendering;

internal static class LckHeadsetCaptureAutoSetup
{
	private static bool _earlySetupAttempted; //Field offset: 0x0

	private static LckHeadsetCaptureRenderFeature CreateFeature() { }

	internal static bool EnsureFeaturePresent() { }

	private static bool EnsureFeaturePresent(bool suppressWarnings) { }

	[RuntimeInitializeOnLoadMethod(1)]
	private static void EnsureFeaturePresentBeforeFirstRender() { }

	private static ScriptableRendererData[] GetRendererDataList(UniversalRenderPipelineAsset asset) { }

	private static bool HasFeature(ScriptableRendererData rendererData) { }

	private static void InvalidateRendererData(ScriptableRendererData data) { }

}

