namespace UnityEngine.Rendering;

[BurstCompile]
internal static class JaggedJobRangeBurst
{
	[UnmanagedFunctionPointer(2)]
	internal delegate ComputeRanges_000003AF$PostfixBurstDelegate
	{

		public ComputeRanges_000003AF$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(int workerThreadCount, int batchSizeHint, int totalLength, bool canExceedBatchSizeHint, in NativeArray<UntypedUnsafeList> sections, ref NativeList<JaggedJobRange> jobRanges, AsyncCallback unnamed_param_6, object unnamed_param_7) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(int workerThreadCount, int batchSizeHint, int totalLength, bool canExceedBatchSizeHint, in NativeArray<UntypedUnsafeList> sections, ref NativeList<JaggedJobRange> jobRanges) { }

	}

	internal struct SplitInfo
	{
		public float4 receiverSphereLightSpace; //Field offset: 0x0
		public float cascadeBlendCullingFactor; //Field offset: 0x10

	}


	private static int ComputeIdealJobCount(int totalLength, int batchSizeHint, int workerThreadCount) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	[MonoPInvokeCallback(typeof(ComputeRanges_000003AF$PostfixBurstDelegate))]
	public static void ComputeRanges(int workerThreadCount, int batchSizeHint, int totalLength, bool canExceedBatchSizeHint, in NativeArray<UntypedUnsafeList> sections, ref NativeList<JaggedJobRange> jobRanges) { }

	[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
	internal static void ComputeRanges$BurstManaged(int workerThreadCount, int batchSizeHint, int totalLength, bool canExceedBatchSizeHint, in NativeArray<UntypedUnsafeList> sections, ref NativeList<JaggedJobRange> jobRanges) { }

}

