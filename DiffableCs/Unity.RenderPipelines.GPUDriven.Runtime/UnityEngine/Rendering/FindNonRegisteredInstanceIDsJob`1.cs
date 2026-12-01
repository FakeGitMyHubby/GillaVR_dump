namespace UnityEngine.Rendering;

internal struct FindNonRegisteredInstanceIDsJob`1 : List<CaptureData>
{
	public const int MaxBatchSize = null; //Field offset: 0x0
	public NativeArray<JaggedJobRange> jobRanges; //Field offset: 0x0
	public JaggedSpan<EntityId> jaggedInstanceIDs; //Field offset: 0x0
	public NativeParallelHashMap<EntityId, T> hashMap; //Field offset: 0x0
	public ParallelWriter<EntityId> outInstanceIDWriter; //Field offset: 0x0

	public void Execute(int jobIndex) { }

}

