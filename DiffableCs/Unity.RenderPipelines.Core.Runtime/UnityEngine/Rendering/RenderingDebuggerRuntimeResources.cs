namespace UnityEngine.Rendering;

internal class RenderingDebuggerRuntimeResources : T, IEquatable<SerializableType<T>>
{
	private enum Version : int
	{
		Initial = null,
		Count = null,
		Last = null,
	}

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

