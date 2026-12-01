namespace UnityEngine.Rendering;

internal struct UpdateLODGroupTransformJob : T
{
	public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
	public NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash; //Field offset: 0x10
	public JaggedSpan<EntityId> jaggedLODGroups; //Field offset: 0x20
	public JaggedSpan<float> jaggedWorldSpaceSizes; //Field offset: 0x40
	public JaggedSpan<float3> jaggedWorldSpaceReferencePoints; //Field offset: 0x60
	public bool requiresGPUUpload; //Field offset: 0x80
	public bool supportDitheringCrossFade; //Field offset: 0x81
	public NativeList<LODGroupData> lodGroupDatas; //Field offset: 0x88
	public NativeList<LODGroupCullingData> lodGroupCullingDatas; //Field offset: 0x90

	public void Execute(int jobIndex) { }

}

