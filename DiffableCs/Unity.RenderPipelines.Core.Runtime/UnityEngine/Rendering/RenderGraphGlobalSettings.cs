namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Render Graph", Order = 50)]
[ElementInfo(Order = 0)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
public class RenderGraphGlobalSettings : T
{
	[DisplayInfo(name = "Rendering", order = 10)]
	private class SettingsPanel : DebugDisplaySettingsPanel
	{

		public SettingsPanel(DebugDisplaySettingsRenderGraph _) { }

	}

	[HideInInspector]
	[SerializeField]
	private Version m_version; //Field offset: 0x10
	[RecreatePipelineOnChange]
	[SerializeField]
	[Tooltip("Enable caching of render graph compilation from one frame to another.")]
	private bool m_EnableCompilationCaching; //Field offset: 0x14
	[RecreatePipelineOnChange]
	[SerializeField]
	[Tooltip("Enable validity checks of render graph in Editor and Development mode. Always disabled in Release build.")]
	private bool m_EnableValidityChecks; //Field offset: 0x15

	public bool enableCompilationCaching
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool enableValidityChecks
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public RenderGraphGlobalSettings() { }

	public bool get_enableCompilationCaching() { }

	public bool get_enableValidityChecks() { }

	public void set_enableCompilationCaching(bool value) { }

	public void set_enableValidityChecks(bool value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

