namespace UnityEngine.Rendering;

[Obsolete("Use GraphicsSettings.GetRenderPipelineSettings<ShaderStrippingSetting>(). #from(2023.3)")]
public interface IShaderVariantSettings
{

	public bool exportShaderVariants
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ShaderVariantLogLevel shaderVariantLogLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool stripDebugVariants
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool get_exportShaderVariants() { }

	public ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	public bool get_stripDebugVariants() { }

	public void set_exportShaderVariants(bool value) { }

	public void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	public void set_stripDebugVariants(bool value) { }

}

