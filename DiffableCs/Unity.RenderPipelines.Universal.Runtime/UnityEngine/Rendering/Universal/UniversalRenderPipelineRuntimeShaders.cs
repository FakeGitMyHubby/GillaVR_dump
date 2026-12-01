namespace UnityEngine.Rendering.Universal;

public class UniversalRenderPipelineRuntimeShaders : KeyValuePair<object, object>, T
{
	private int m_Version; //Field offset: 0x10
	private Shader m_FallbackErrorShader; //Field offset: 0x18
	internal Shader m_BlitHDROverlay; //Field offset: 0x20
	internal Shader m_CoreBlitPS; //Field offset: 0x28
	internal Shader m_CoreBlitColorAndDepthPS; //Field offset: 0x30
	private Shader m_SamplingPS; //Field offset: 0x38
	private Shader m_TerrainDetailLit; //Field offset: 0x40
	private Shader m_TerrainDetailGrassBillboard; //Field offset: 0x48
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

	public Shader terrainDetailGrassBillboardShader
	{
		 get { } //Length: 140
		 set { } //Length: 148
	}

	public Shader terrainDetailGrassShader
	{
		 get { } //Length: 140
		 set { } //Length: 148
	}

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

