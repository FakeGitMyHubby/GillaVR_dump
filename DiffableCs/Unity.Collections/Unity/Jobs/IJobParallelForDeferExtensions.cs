namespace Unity.Jobs;

[Extension]
public static class IJobParallelForDeferExtensions
{
	public delegate ExecuteJobFunction
	{

		public ExecuteJobFunction(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref T jobData, ref JobRanges ranges, IAsyncResult result) { }

		public virtual void Invoke(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

	}


	public static void EarlyJobInit() { }

	[Extension]
	public static JobHandle Schedule(T jobData, NativeList<U> list, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle Schedule(T jobData, int* forEachCount, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleByRef(ref T jobData, NativeList<U> list, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleByRef(ref T jobData, int* forEachCount, int innerloopBatchCount, JobHandle dependsOn = null) { }

	private static JobHandle ScheduleInternal(ref T jobData, int innerloopBatchCount, void* forEachListPtr, void* atomicSafetyHandlePtr, JobHandle dependsOn) { }

}

