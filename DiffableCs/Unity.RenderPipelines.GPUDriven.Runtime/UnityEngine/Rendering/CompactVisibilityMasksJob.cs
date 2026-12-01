namespace UnityEngine.Rendering;

internal struct CompactVisibilityMasksJob : T
{
	public const int MaxBatchSize = null; //Field offset: 0x0
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x0
	public ParallelBitArray compactedVisibilityMasks; //Field offset: 0x10

	public void Execute(int startIndex, int count) { }

}

