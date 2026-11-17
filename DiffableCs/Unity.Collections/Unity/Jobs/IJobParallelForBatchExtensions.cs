namespace Unity.Jobs;

[Extension]
public static class IJobParallelForBatchExtensions
{
	internal delegate ExecuteJobFunction
	{

		public ExecuteJobFunction(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref T jobData, ref JobRanges ranges, IAsyncResult result) { }

		public virtual void Invoke(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	[Extension]
	public static void Run(T jobData, int arrayLength, int indicesPerJobCount) { }

	[Extension]
	public static void RunBatch(T jobData, int arrayLength) { }

	[Extension]
	public static void RunBatchByRef(ref T jobData, int arrayLength) { }

	[Extension]
	public static void RunByRef(ref T jobData, int arrayLength, int indicesPerJobCount) { }

	[Extension]
	public static JobHandle Schedule(T jobData, int arrayLength, int indicesPerJobCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleBatch(T jobData, int arrayLength, int indicesPerJobCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleBatchByRef(ref T jobData, int arrayLength, int indicesPerJobCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleByRef(ref T jobData, int arrayLength, int indicesPerJobCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleParallel(T jobData, int arrayLength, int indicesPerJobCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleParallelByRef(ref T jobData, int arrayLength, int indicesPerJobCount, JobHandle dependsOn = null) { }

}

