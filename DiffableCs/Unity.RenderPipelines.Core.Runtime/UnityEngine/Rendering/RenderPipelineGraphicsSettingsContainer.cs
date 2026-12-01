namespace UnityEngine.Rendering;

public class RenderPipelineGraphicsSettingsContainer : T
{
	private RenderPipelineGraphicsSettingsCollection m_RuntimeSettings; //Field offset: 0x10

	public List<IRenderPipelineGraphicsSettings> settingsList
	{
		 get { } //Length: 24
	}

	public RenderPipelineGraphicsSettingsContainer() { }

	public List<IRenderPipelineGraphicsSettings> get_settingsList() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}

