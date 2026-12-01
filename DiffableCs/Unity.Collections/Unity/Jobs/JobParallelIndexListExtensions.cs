namespace Unity.Jobs;

public static class JobParallelIndexListExtensions
{

	public static JobHandle ScheduleAppend(TResult jobData, NativeList<int> indices, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	public static JobHandle ScheduleFilter(TElem jobData, NativeList<int> indices, int innerloopBatchCount, JobHandle dependsOn = null) { }

}

