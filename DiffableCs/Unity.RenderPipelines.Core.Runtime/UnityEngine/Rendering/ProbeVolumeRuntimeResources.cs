namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class ProbeVolumeRuntimeResources : T, T8
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[Header("Runtime")]
	[ResourcePath("Runtime/Lighting/ProbeVolume/ProbeVolumeBlendStates.compute", 0)]
	public ComputeShader probeVolumeBlendStatesCS; //Field offset: 0x18
	[ResourcePath("Runtime/Lighting/ProbeVolume/ProbeVolumeUploadData.compute", 0)]
	public ComputeShader probeVolumeUploadDataCS; //Field offset: 0x20
	[ResourcePath("Runtime/Lighting/ProbeVolume/ProbeVolumeUploadDataL2.compute", 0)]
	public ComputeShader probeVolumeUploadDataL2CS; //Field offset: 0x28

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeRuntimeResources() { }

	public int get_version() { }

}

