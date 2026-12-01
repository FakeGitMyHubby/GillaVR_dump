namespace UnityEngine.Rendering;

internal struct UpdateLODGroupDataJob : List<BehaviourList>
{
	public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
	public NativeArray<GPUInstanceIndex> lodGroupInstances; //Field offset: 0x10
	public LODGroupUpdateBatch updateBatch; //Field offset: 0x20
	public bool supportDitheringCrossFade; //Field offset: 0xE8
	public NativeArray<LODGroupData> lodGroupsData; //Field offset: 0xF0
	public NativeArray<LODGroupCullingData> lodGroupsCullingData; //Field offset: 0x100
	public UnsafeAtomicCounter32 rendererCount; //Field offset: 0x110

	public void Execute(int jobIndex) { }

}

