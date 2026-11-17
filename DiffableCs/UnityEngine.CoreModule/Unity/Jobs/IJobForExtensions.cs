namespace Unity.Jobs;

[Extension]
public static class IJobForExtensions
{
	[CompilerGenerated]
	private static class <>O
	{
		public static ExecuteJobFunction<T> <0>__Execute; //Field offset: 0x0

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	[Extension]
	public static JobHandle ScheduleParallel(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependency) { }

	[Extension]
	public static JobHandle ScheduleParallelByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependency) { }

}

