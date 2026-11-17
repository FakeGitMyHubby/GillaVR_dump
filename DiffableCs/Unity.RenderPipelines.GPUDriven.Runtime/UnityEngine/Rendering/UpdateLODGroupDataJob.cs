namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct UpdateLODGroupDataJob : T
{
	[ReadOnly]
	public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<GPUInstanceIndex> lodGroupInstances; //Field offset: 0x10
	[ReadOnly]
	public LODGroupUpdateBatch updateBatch; //Field offset: 0x20
	[ReadOnly]
	public bool supportDitheringCrossFade; //Field offset: 0xE8
	public NativeArray<LODGroupData> lodGroupsData; //Field offset: 0xF0
	public NativeArray<LODGroupCullingData> lodGroupsCullingData; //Field offset: 0x100
	[NativeDisableUnsafePtrRestriction]
	public UnsafeAtomicCounter32 rendererCount; //Field offset: 0x110

	public void Execute(int jobIndex) { }

}

