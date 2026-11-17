namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct UpdateLODGroupTransformJob : IEnumerable<T>
{
	[ReadOnly]
	public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
	[ReadOnly]
	public NativeParallelHashMap<EntityId, GPUInstanceIndex> lodGroupDataHash; //Field offset: 0x10
	[ReadOnly]
	public JaggedSpan<EntityId> jaggedLODGroups; //Field offset: 0x20
	[ReadOnly]
	public JaggedSpan<float> jaggedWorldSpaceSizes; //Field offset: 0x40
	[ReadOnly]
	public JaggedSpan<float3> jaggedWorldSpaceReferencePoints; //Field offset: 0x60
	[ReadOnly]
	public bool requiresGPUUpload; //Field offset: 0x80
	[ReadOnly]
	public bool supportDitheringCrossFade; //Field offset: 0x81
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public NativeList<LODGroupData> lodGroupDatas; //Field offset: 0x88
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeList<LODGroupCullingData> lodGroupCullingDatas; //Field offset: 0x90

	public void Execute(int jobIndex) { }

}

