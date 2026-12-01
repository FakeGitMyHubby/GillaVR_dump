namespace UnityEngine.Rendering.Universal;

internal class OnTilePostProcessResource : KeyValuePair<PlayerRef, int>, T
{
	private int m_Version; //Field offset: 0x10
	private Shader m_UberPostShader; //Field offset: 0x18

	public Shader uberPostShader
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

	public OnTilePostProcessResource() { }

	public Shader get_uberPostShader() { }

	public int get_version() { }

	public void set_uberPostShader(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

