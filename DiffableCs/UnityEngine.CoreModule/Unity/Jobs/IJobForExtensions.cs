namespace Unity.Jobs;

public static class IJobForExtensions
{
	private static class <>O
	{
		public static ExecuteJobFunction<T> <0>__Execute; //Field offset: 0x0

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	public static JobHandle ScheduleParallel(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependency) { }

	public static JobHandle ScheduleParallelByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependency) { }

}

