namespace UnityEngine.Rendering;

public sealed class VrsRenderPipelineRuntimeResources : IEquatable<VolumeParameter<T>>, T
{
	private ComputeShader m_TextureComputeShader; //Field offset: 0x10
	private Shader m_VisualizationShader; //Field offset: 0x18
	private VrsLut m_VisualizationLookupTable; //Field offset: 0x20
	private VrsLut m_ConversionLookupTable; //Field offset: 0x28

	public VrsLut conversionLookupTable
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader textureComputeShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 8
	}

	public VrsLut visualizationLookupTable
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader visualizationShader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public VrsRenderPipelineRuntimeResources() { }

	public VrsLut get_conversionLookupTable() { }

	public ComputeShader get_textureComputeShader() { }

	public int get_version() { }

	public VrsLut get_visualizationLookupTable() { }

	public Shader get_visualizationShader() { }

	public void set_conversionLookupTable(VrsLut value) { }

	public void set_textureComputeShader(ComputeShader value) { }

	public void set_visualizationLookupTable(VrsLut value) { }

	public void set_visualizationShader(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

