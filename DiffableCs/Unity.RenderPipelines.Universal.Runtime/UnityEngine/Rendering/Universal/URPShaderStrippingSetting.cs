namespace UnityEngine.Rendering.Universal;

public class URPShaderStrippingSetting : KeyValuePair<PlayerRef, __Il2CppByteEnum>
{
	internal enum Version : int
	{
		Initial = null,
	}

	private Version m_Version; //Field offset: 0x10
	private bool m_StripUnusedPostProcessingVariants; //Field offset: 0x14
	private bool m_StripUnusedVariants; //Field offset: 0x15
	private bool m_StripScreenCoordOverrideVariants; //Field offset: 0x16

	public bool stripScreenCoordOverrideVariants
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool stripUnusedPostProcessingVariants
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool stripUnusedVariants
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int version
	{
		 get { } //Length: 8
	}

	public URPShaderStrippingSetting() { }

	public bool get_stripScreenCoordOverrideVariants() { }

	public bool get_stripUnusedPostProcessingVariants() { }

	public bool get_stripUnusedVariants() { }

	public int get_version() { }

	public void set_stripScreenCoordOverrideVariants(bool value) { }

	public void set_stripUnusedPostProcessingVariants(bool value) { }

	public void set_stripUnusedVariants(bool value) { }

}

