namespace UnityEngine.Rendering.Universal;

public class UniversalRenderPipelineRuntimeXRResources : KeyValuePair<PieceKey, __Canon>, T
{
	private Shader m_xrOcclusionMeshPS; //Field offset: 0x10
	private Shader m_xrMirrorViewPS; //Field offset: 0x18
	private Shader m_xrMotionVector; //Field offset: 0x20

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		 get { } //Length: 8
	}

	internal bool valid
	{
		 get { } //Length: 196
	}

	public int version
	{
		 get { } //Length: 8
	}

	public Shader xrMirrorViewPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader xrMotionVector
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader xrOcclusionMeshPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public UniversalRenderPipelineRuntimeXRResources() { }

	internal bool get_valid() { }

	public int get_version() { }

	public Shader get_xrMirrorViewPS() { }

	public Shader get_xrMotionVector() { }

	public Shader get_xrOcclusionMeshPS() { }

	public void set_xrMirrorViewPS(Shader value) { }

	public void set_xrMotionVector(Shader value) { }

	public void set_xrOcclusionMeshPS(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

