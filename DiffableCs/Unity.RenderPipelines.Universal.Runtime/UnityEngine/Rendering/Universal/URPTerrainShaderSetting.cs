namespace UnityEngine.Rendering.Universal;

public class URPTerrainShaderSetting : T
{
	internal enum Version : int
	{
		Initial = null,
	}

	private Version m_Version; //Field offset: 0x10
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

