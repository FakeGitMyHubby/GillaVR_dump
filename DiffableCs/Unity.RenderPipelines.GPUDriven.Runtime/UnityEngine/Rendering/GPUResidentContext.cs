namespace UnityEngine.Rendering;

internal class GPUResidentContext : IEnumerable<T>
{
	private InstanceDataSystem m_InstanceDataSystem; //Field offset: 0x10
	private LODGroupDataSystem m_LODGroupDataSystem; //Field offset: 0x18
	private InstanceCuller m_Culler; //Field offset: 0x20
	private OcclusionCullingCommon m_OcclusionCullingCommon; //Field offset: 0x28
	private InstanceCullingBatcher m_InstanceCullingBatcher; //Field offset: 0x30
	private GPUResidentDrawerResources m_Resources; //Field offset: 0x38
	private DebugRendererBatcherStats m_DebugStats; //Field offset: 0x40
	public SphericalHarmonicsL2 cachedAmbientProbe; //Field offset: 0x48
	public readonly float smallMeshScreenPercentage; //Field offset: 0xB4

	public InstanceCullingBatcher batcher
	{
		 get { } //Length: 8
	}

	public InstanceCuller culler
	{
		 get { } //Length: 8
	}

	internal DebugRendererBatcherStats debugStats
	{
		 get { } //Length: 8
	}

	public InstanceDataSystem instanceDataSystem
	{
		 get { } //Length: 8
	}

	public LODGroupDataSystem lodGroupDataSystem
	{
		 get { } //Length: 8
	}

	internal OcclusionCullingCommon occlusionCullingCommon
	{
		 get { } //Length: 8
	}

	public GPUResidentDrawerResources resources
	{
		 get { } //Length: 8
	}

	public GPUResidentContext(in GPUResidentDrawerSettings settings, InstanceDataSystem instanceDataSystem, LODGroupDataSystem lodGroupDataSystem, InstanceCuller culler, OcclusionCullingCommon occlusionCullingCommon, InstanceCullingBatcher instanceCullingBatcher, GPUResidentDrawerResources resources) { }

	public void Dispose() { }

	public InstanceCullingBatcher get_batcher() { }

	public InstanceCuller get_culler() { }

	internal DebugRendererBatcherStats get_debugStats() { }

	public InstanceDataSystem get_instanceDataSystem() { }

	public LODGroupDataSystem get_lodGroupDataSystem() { }

	internal OcclusionCullingCommon get_occlusionCullingCommon() { }

	public GPUResidentDrawerResources get_resources() { }

}

