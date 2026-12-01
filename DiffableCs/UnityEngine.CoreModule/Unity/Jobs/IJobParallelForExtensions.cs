namespace Unity.Jobs;

public static class IJobParallelForExtensions
{
	private static class <>O
	{
		public static ExecuteJobFunction<T> <0>__Execute; //Field offset: 0x0

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	public static void RunByRef(ref T jobData, int arrayLength) { }

	public static JobHandle Schedule(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	public static JobHandle ScheduleByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}

