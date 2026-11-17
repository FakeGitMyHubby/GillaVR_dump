namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct FindNonRegisteredInstanceIDsJob`1 : T
{
	public const int MaxBatchSize = null; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
	[ReadOnly]
	public JaggedSpan<EntityId> jaggedInstanceIDs; //Field offset: 0x0
	[ReadOnly]
	public NativeParallelHashMap<EntityId, T> hashMap; //Field offset: 0x0
	[WriteOnly]
	public ParallelWriter<EntityId> outInstanceIDWriter; //Field offset: 0x0

	public void Execute(int jobIndex) { }

}

