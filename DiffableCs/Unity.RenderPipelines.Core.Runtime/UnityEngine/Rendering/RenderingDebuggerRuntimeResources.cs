namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R : Rendering Debugger Resources", Order = 100)]
[ElementInfo(Order = 0)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class RenderingDebuggerRuntimeResources : T8, T
{
	private enum Version : int
	{
		Initial = null,
		Count = null,
		Last = null,
	}

	[HideInInspector]
	[SerializeField]
	private Version m_version; //Field offset: 0x10

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		 get { } //Length: 8
	}

	public RenderingDebuggerRuntimeResources() { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	private int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

