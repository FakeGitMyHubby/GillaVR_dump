namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: Runtime Shaders", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class UniversalRenderPipelineRuntimeTerrainShaders : T, AlignOfHelper<Keyframe>
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Shaders/Terrain/TerrainDetailLit.shader", 0)]
	[SerializeField]
	private Shader m_TerrainDetailLit; //Field offset: 0x18
	[ResourcePath("Shaders/Terrain/WavingGrassBillboard.shader", 0)]
	[SerializeField]
	private Shader m_TerrainDetailGrassBillboard; //Field offset: 0x20
	[ResourcePath("Shaders/Terrain/WavingGrass.shader", 0)]
	[SerializeField]
	private Shader m_TerrainDetailGrass; //Field offset: 0x28

	public Shader terrainDetailGrassBillboardShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader terrainDetailGrassShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader terrainDetailLitShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 148
	}

	public int version
	{
		 get { } //Length: 8
	}

	public UniversalRenderPipelineRuntimeTerrainShaders() { }

	public Shader get_terrainDetailGrassBillboardShader() { }

	public Shader get_terrainDetailGrassShader() { }

	public Shader get_terrainDetailLitShader() { }

	public int get_version() { }

	public void set_terrainDetailGrassBillboardShader(Shader value) { }

	public void set_terrainDetailGrassShader(Shader value) { }

	public void set_terrainDetailLitShader(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

