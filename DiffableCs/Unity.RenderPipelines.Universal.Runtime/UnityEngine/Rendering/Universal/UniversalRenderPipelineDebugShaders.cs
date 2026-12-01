namespace UnityEngine.Rendering.Universal;

public class UniversalRenderPipelineDebugShaders : KeyValuePair<NotificationType, LckBaseNotification>, T
{
	private Shader m_DebugReplacementPS; //Field offset: 0x10
	private Shader m_HdrDebugViewPS; //Field offset: 0x18
	private ComputeShader m_ProbeVolumeSamplingDebugComputeShader; //Field offset: 0x20

	public Shader debugReplacementPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public Shader hdrDebugViewPS
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public ComputeShader probeVolumeSamplingDebugComputeShader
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

	public UniversalRenderPipelineDebugShaders() { }

	public Shader get_debugReplacementPS() { }

	public Shader get_hdrDebugViewPS() { }

	public ComputeShader get_probeVolumeSamplingDebugComputeShader() { }

	public int get_version() { }

	public void set_debugReplacementPS(Shader value) { }

	public void set_hdrDebugViewPS(Shader value) { }

	public void set_probeVolumeSamplingDebugComputeShader(ComputeShader value) { }

	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

