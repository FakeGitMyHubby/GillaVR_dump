namespace UnityEngine.Rendering.Universal;

internal class ScreenSpaceAmbientOcclusionPersistentResources : KeyValuePair<PlayerRef, NetworkId>, T
{
	private Shader m_Shader; //Field offset: 0x10
	private int m_Version; //Field offset: 0x18

	public bool isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public Shader Shader
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int version
	{
		 get { } //Length: 8
	}

	public ScreenSpaceAmbientOcclusionPersistentResources() { }

	public bool get_isAvailableInPlayerBuild() { }

	public Shader get_Shader() { }

	public int get_version() { }

	public void set_Shader(Shader value) { }

}

