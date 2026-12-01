namespace UnityEngine.Rendering.Universal;

internal class ScreenSpaceAmbientOcclusionDynamicResources : KeyValuePair<PlayerRef, float>, T
{
	private Texture2D[] m_BlueNoise256Textures; //Field offset: 0x10
	private int m_Version; //Field offset: 0x18

	public Texture2D[] BlueNoise256Textures
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 8
	}

	public ScreenSpaceAmbientOcclusionDynamicResources() { }

	public Texture2D[] get_BlueNoise256Textures() { }

	public bool get_isAvailableInPlayerBuild() { }

	public int get_version() { }

	public void set_BlueNoise256Textures(Texture2D[] value) { }

}

