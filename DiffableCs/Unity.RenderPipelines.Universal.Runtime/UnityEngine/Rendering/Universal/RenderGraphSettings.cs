namespace UnityEngine.Rendering.Universal;

public class RenderGraphSettings : T
{
	public enum IntermediateTextureUsage : int
	{
		Unknown = null,
		Required = null,
		NotRequired = null,
	}

	private Version m_Version; //Field offset: 0x10

	public bool enableRenderCompatibilityMode
	{
		 get { } //Length: 8
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	public int version
	{
		 get { } //Length: 8
	}

	public RenderGraphSettings() { }

	public bool get_enableRenderCompatibilityMode() { }

	public int get_version() { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

