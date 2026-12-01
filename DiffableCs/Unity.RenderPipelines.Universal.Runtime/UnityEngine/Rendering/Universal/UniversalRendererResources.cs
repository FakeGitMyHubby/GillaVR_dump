namespace UnityEngine.Rendering.Universal;

public class UniversalRendererResources : KeyValuePair<PlayerRef, List<Heard>>, T
{
	private int m_Version; //Field offset: 0x10
	private Shader m_CopyDepthPS; //Field offset: 0x18
	private Shader m_CameraMotionVector; //Field offset: 0x20
	private Shader m_StencilDeferredPS; //Field offset: 0x28
	private Shader m_ClusterDeferred; //Field offset: 0x30
	private Shader m_StencilDitherMaskSeedPS; //Field offset: 0x38
	private Shader m_DBufferClear; //Field offset: 0x40

	public Shader cameraMotionVector
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader clusterDeferred
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader copyDepthPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader decalDBufferClear
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader stencilDeferredPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader stencilDitherMaskSeedPS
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

	public UniversalRendererResources() { }

	public Shader get_cameraMotionVector() { }

	public Shader get_clusterDeferred() { }

	public Shader get_copyDepthPS() { }

	public Shader get_decalDBufferClear() { }

	public Shader get_stencilDeferredPS() { }

	public Shader get_stencilDitherMaskSeedPS() { }

	public int get_version() { }

	public void set_cameraMotionVector(Shader value) { }

	public void set_clusterDeferred(Shader value) { }

	public void set_copyDepthPS(Shader value) { }

	public void set_decalDBufferClear(Shader value) { }

	public void set_stencilDeferredPS(Shader value) { }

	public void set_stencilDitherMaskSeedPS(Shader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

