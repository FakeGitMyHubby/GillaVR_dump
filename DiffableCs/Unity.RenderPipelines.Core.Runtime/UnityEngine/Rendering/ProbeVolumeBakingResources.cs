namespace UnityEngine.Rendering;

[CategoryInfo(Name = "R: Adaptive Probe Volumes", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
internal class ProbeVolumeBakingResources : T, TRet
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[Header("Baking")]
	[ResourcePath("Editor/Lighting/ProbeVolume/ProbeVolumeCellDilation.compute", 0)]
	public ComputeShader dilationShader; //Field offset: 0x18
	[ResourcePath("Editor/Lighting/ProbeVolume/ProbeVolumeSubdivide.compute", 0)]
	public ComputeShader subdivideSceneCS; //Field offset: 0x20
	[ResourcePath("Editor/Lighting/ProbeVolume/VoxelizeScene.shader", 0)]
	public Shader voxelizeSceneShader; //Field offset: 0x28
	[ResourcePath("Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader", 0)]
	public ComputeShader traceVirtualOffsetCS; //Field offset: 0x30
	[ResourcePath("Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader", 0)]
	public RayTracingShader traceVirtualOffsetRT; //Field offset: 0x38
	[ResourcePath("Editor/Lighting/ProbeVolume/DynamicGI/DynamicGISkyOcclusion.urtshader", 0)]
	public ComputeShader skyOcclusionCS; //Field offset: 0x40
	[ResourcePath("Editor/Lighting/ProbeVolume/DynamicGI/DynamicGISkyOcclusion.urtshader", 0)]
	public RayTracingShader skyOcclusionRT; //Field offset: 0x48
	[ResourcePath("Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader", 0)]
	public ComputeShader renderingLayerCS; //Field offset: 0x50
	[ResourcePath("Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader", 0)]
	public RayTracingShader renderingLayerRT; //Field offset: 0x58

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeBakingResources() { }

	public int get_version() { }

}

