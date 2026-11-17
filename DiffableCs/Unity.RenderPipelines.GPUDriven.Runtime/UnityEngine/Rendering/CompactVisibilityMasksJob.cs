namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct CompactVisibilityMasksJob : IEnumerable<U>
{
	public const int MaxBatchSize = null; //Field offset: 0x0
	[ReadOnly]
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x0
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public ParallelBitArray compactedVisibilityMasks; //Field offset: 0x10

	public void Execute(int startIndex, int count) { }

}

