namespace UnityEngine.Rendering;

internal class ProbeVolumeBakingResources : IEquatable<FixedList4096Bytes<T>>, T
{
	private int m_Version; //Field offset: 0x10
	public ComputeShader dilationShader; //Field offset: 0x18
	public ComputeShader subdivideSceneCS; //Field offset: 0x20
	public Shader voxelizeSceneShader; //Field offset: 0x28
	public ComputeShader traceVirtualOffsetCS; //Field offset: 0x30
	public RayTracingShader traceVirtualOffsetRT; //Field offset: 0x38
	public ComputeShader skyOcclusionCS; //Field offset: 0x40
	public RayTracingShader skyOcclusionRT; //Field offset: 0x48
	public ComputeShader renderingLayerCS; //Field offset: 0x50
	public RayTracingShader renderingLayerRT; //Field offset: 0x58

	public int version
	{
		 get { } //Length: 8
	}

	public ProbeVolumeBakingResources() { }

	public int get_version() { }

}

