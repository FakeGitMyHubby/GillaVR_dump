namespace UnityEngine.Rendering;

[BurstCompile]
internal static class CPUDrawInstanceDataBurst
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate RemoveDrawInstanceIndices_00000018$PostfixBurstDelegate
	{

		public RemoveDrawInstanceIndices_00000018$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(in NativeArray<int> drawInstanceIndicesSorted, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(in NativeArray<int> drawInstanceIndicesSorted, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches) { }

	}


	private static void RemoveDrawBatch(in DrawKey key, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(RemoveDrawInstanceIndices_00000018$PostfixBurstDelegate))]
	public static void RemoveDrawInstanceIndices(in NativeArray<int> drawInstanceIndicesSorted, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void RemoveDrawInstanceIndices$BurstManaged(in NativeArray<int> drawInstanceIndicesSorted, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches) { }

	private static void RemoveDrawRange(in RangeKey key, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges) { }

}

