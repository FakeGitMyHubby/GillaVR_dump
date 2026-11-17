namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: Runtime Shaders", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class UniversalRenderPipelineRuntimeShaders : T, AlignOfHelper<JobHandle>
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Shaders/Utils/FallbackError.shader", 0)]
	[SerializeField]
	private Shader m_FallbackErrorShader; //Field offset: 0x18
	[ResourcePath("Shaders/Utils/BlitHDROverlay.shader", 0)]
	[SerializeField]
	internal Shader m_BlitHDROverlay; //Field offset: 0x20
	[ResourcePath("Shaders/Utils/CoreBlit.shader", 0)]
	[SerializeField]
	internal Shader m_CoreBlitPS; //Field offset: 0x28
	[ResourcePath("Shaders/Utils/CoreBlitColorAndDepth.shader", 0)]
	[SerializeField]
	internal Shader m_CoreBlitColorAndDepthPS; //Field offset: 0x30
	[ResourcePath("Shaders/Utils/Sampling.shader", 0)]
	[SerializeField]
	private Shader m_SamplingPS; //Field offset: 0x38
	[Header("Terrain")]
	[HideInInspector]
	[SerializeField]
	private Shader m_TerrainDetailLit; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private Shader m_TerrainDetailGrassBillboard; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private Shader m_TerrainDetailGrass; //Field offset: 0x50

	public Shader blitHDROverlay
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader coreBlitColorAndDepthPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader coreBlitPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader fallbackErrorShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader samplingPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	[Obsolete("terrainDetailGrassBillboardShader is obsolete. Use UniversalRenderPipelineRuntimeTerrainShaders.terrainDetailGrassBillboardShader instead.", False)]
	public Shader terrainDetailGrassBillboardShader
	{
		 get { } //Length: 140
		 set { } //Length: 148
	}

	[Obsolete("terrainDetailGrassShader is obsolete; Use UniversalRenderPipelineRuntimeTerrainShaders.terrainDetailGrassShader instead.)", False)]
	public Shader terrainDetailGrassShader
	{
		 get { } //Length: 140
		 set { } //Length: 148
	}

	[Obsolete("terrainDetailLitShader is obsolete. Use UniversalRenderPipelineRuntimeTerrainShaders.terrainDetailLitShader instead.", False)]
	public Shader terrainDetailLitShader
	{
		 get { } //Length: 140
		 set { } //Length: 148
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 8
	}

	public UniversalRenderPipelineRuntimeShaders() { }

	internal void ClearOriginalTerrainDetailShaders() { }

	public Shader get_blitHDROverlay() { }

	public Shader get_coreBlitColorAndDepthPS() { }

	public Shader get_coreBlitPS() { }

	public Shader get_fallbackErrorShader() { }

	public Shader get_samplingPS() { }

	public Shader get_terrainDetailGrassBillboardShader() { }

	public Shader get_terrainDetailGrassShader() { }

	public Shader get_terrainDetailLitShader() { }

	public int get_version() { }

	internal Shader GetOriginalTerrainDetailGrassBillboardShader() { }

	internal Shader GetOriginalTerrainDetailGrassShader() { }

	internal Shader GetOriginalTerrainDetailLitShader() { }

	public void set_blitHDROverlay(Shader value) { }

	public void set_coreBlitColorAndDepthPS(Shader value) { }

	public void set_coreBlitPS(Shader value) { }

	public void set_fallbackErrorShader(Shader value) { }

	public void set_samplingPS(Shader value) { }

	public void set_terrainDetailGrassBillboardShader(Shader value) { }

	public void set_terrainDetailGrassShader(Shader value) { }

	public void set_terrainDetailLitShader(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

