namespace Unity.Jobs;

[Extension]
public static class IJobParallelForExtensions
{
	[CompilerGenerated]
	private static class <>O
	{
		public static ExecuteJobFunction<T> <0>__Execute; //Field offset: 0x0

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	[Extension]
	public static void RunByRef(ref T jobData, int arrayLength) { }

	[Extension]
	public static JobHandle Schedule(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}

