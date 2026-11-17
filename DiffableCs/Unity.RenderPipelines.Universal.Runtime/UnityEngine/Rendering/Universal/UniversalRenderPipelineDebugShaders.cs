namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: Debug Shaders", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class UniversalRenderPipelineDebugShaders : T, AlignOfHelper<JaggedJobRange>
{
	[ResourcePath("Shaders/Debug/DebugReplacement.shader", 0)]
	[SerializeField]
	private Shader m_DebugReplacementPS; //Field offset: 0x10
	[ResourcePath("Shaders/Debug/HDRDebugView.shader", 0)]
	[SerializeField]
	private Shader m_HdrDebugViewPS; //Field offset: 0x18
	[ResourcePath("Shaders/Debug/ProbeVolumeSamplingDebugPositionNormal.compute", 0)]
	[SerializeField]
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

