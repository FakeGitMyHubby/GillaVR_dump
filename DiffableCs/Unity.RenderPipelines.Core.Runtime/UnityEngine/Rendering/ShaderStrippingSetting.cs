namespace UnityEngine.Rendering;

public class ShaderStrippingSetting : T
{
	private enum Version : int
	{
		Initial = null,
		Count = null,
		Last = null,
	}

	private Version m_Version; //Field offset: 0x10
	private bool m_ExportShaderVariants; //Field offset: 0x14
	private ShaderVariantLogLevel m_ShaderVariantLogLevel; //Field offset: 0x18
	private bool m_StripRuntimeDebugShaders; //Field offset: 0x1C

	public bool exportShaderVariants
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ShaderVariantLogLevel shaderVariantLogLevel
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool stripRuntimeDebugShaders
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

	public ShaderStrippingSetting() { }

	public bool get_exportShaderVariants() { }

	public ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	public bool get_stripRuntimeDebugShaders() { }

	public int get_version() { }

	public void set_exportShaderVariants(bool value) { }

	public void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	public void set_stripRuntimeDebugShaders(bool value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

