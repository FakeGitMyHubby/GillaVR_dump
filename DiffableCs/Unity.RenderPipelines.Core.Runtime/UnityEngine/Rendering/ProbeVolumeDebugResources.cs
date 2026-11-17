namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class ProbeVolumeDebugResources : T, T8
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[Header("Debug")]
	[ResourcePath("Runtime/Debug/ProbeVolumeDebug.shader", 0)]
	public Shader probeVolumeDebugShader; //Field offset: 0x18
	[ResourcePath("Runtime/Debug/ProbeVolumeFragmentationDebug.shader", 0)]
	public Shader probeVolumeFragmentationDebugShader; //Field offset: 0x20
	[ResourcePath("Runtime/Debug/ProbeVolumeSamplingDebug.shader", 0)]
	public Shader probeVolumeSamplingDebugShader; //Field offset: 0x28
	[ResourcePath("Runtime/Debug/ProbeVolumeOffsetDebug.shader", 0)]
	public Shader probeVolumeOffsetDebugShader; //Field offset: 0x30
	[ResourcePath("Runtime/Debug/ProbeSamplingDebugMesh.fbx", 0)]
	public Mesh probeSamplingDebugMesh; //Field offset: 0x38
	[ResourcePath("Runtime/Debug/ProbeVolumeNumbersDisplayTex.png", 0)]
	public Texture2D numbersDisplayTex; //Field offset: 0x40

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeDebugResources() { }

	public int get_version() { }

}

