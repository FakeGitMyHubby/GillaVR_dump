namespace UnityEngine.Rendering.Universal;

[DisallowMultipleRendererFeature("Screen Space Ambient Occlusion")]
[SupportedOnRenderer(typeof(UniversalRendererData))]
[Tooltip("The Ambient Occlusion effect darkens creases, holes, intersections and surfaces that are close to each other.")]
public class ScreenSpaceAmbientOcclusion : ScriptableRendererFeature
{
	internal const string k_AOInterleavedGradientKeyword = null; //Field offset: 0x0
	internal const string k_AOBlueNoiseKeyword = null; //Field offset: 0x0
	internal const string k_OrthographicCameraKeyword = null; //Field offset: 0x0
	internal const string k_SourceDepthLowKeyword = null; //Field offset: 0x0
	internal const string k_SourceDepthMediumKeyword = null; //Field offset: 0x0
	internal const string k_SourceDepthHighKeyword = null; //Field offset: 0x0
	internal const string k_SourceDepthNormalsKeyword = null; //Field offset: 0x0
	internal const string k_SampleCountLowKeyword = null; //Field offset: 0x0
	internal const string k_SampleCountMediumKeyword = null; //Field offset: 0x0
	internal const string k_SampleCountHighKeyword = null; //Field offset: 0x0
	[SerializeField]
	private ScreenSpaceAmbientOcclusionSettings m_Settings; //Field offset: 0x28
	private Material m_Material; //Field offset: 0x30
	private ScreenSpaceAmbientOcclusionPass m_SSAOPass; //Field offset: 0x38
	private Shader m_Shader; //Field offset: 0x40
	private Texture2D[] m_BlueNoise256Textures; //Field offset: 0x48

	internal ScreenSpaceAmbientOcclusionSettings settings
	{
		 get { } //Length: 8
	}

	public ScreenSpaceAmbientOcclusion() { }

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public override void Create() { }

	protected override void Dispose(bool disposing) { }

	internal ScreenSpaceAmbientOcclusionSettings get_settings() { }

	private bool TryPrepareResources() { }

}

