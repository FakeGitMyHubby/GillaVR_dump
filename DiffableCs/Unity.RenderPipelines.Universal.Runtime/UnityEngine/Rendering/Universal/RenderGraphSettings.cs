namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "Render Graph", Order = 50)]
[ElementInfo(Order = -10)]
[Obsolete("These settings are not used. #from(6000.4)", False)]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class RenderGraphSettings : AlignOfHelper<Plane>
{
	[Obsolete("This enum is not used. #from(6000.3)", False)]
	public enum IntermediateTextureUsage : int
	{
		Unknown = null,
		Required = null,
		NotRequired = null,
	}

	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x10

	[Obsolete("This property is not used. #from(6000.4)", False)]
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

