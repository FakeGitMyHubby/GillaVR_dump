namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "Terrain Shader Inclusion Settings", Order = 50)]
[ElementInfo(Order = 10)]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class URPTerrainShaderSetting : AlignOfHelper<RangeInt>
{
	internal enum Version : int
	{
		Initial = null,
	}

	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Include terrain shaders in build even if not referenced.")]
	private bool m_IncludeTerrainShaders; //Field offset: 0x14

	public bool includeTerrainShaders
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int version
	{
		 get { } //Length: 8
	}

	public URPTerrainShaderSetting() { }

	public bool get_includeTerrainShaders() { }

	public int get_version() { }

	public void set_includeTerrainShaders(bool value) { }

}

