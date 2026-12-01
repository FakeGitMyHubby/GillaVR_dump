namespace Unity.Jobs;

public struct JobHandle : T
{
	internal ulong jobGroup; //Field offset: 0x0
	internal int version; //Field offset: 0x8

	public bool IsCompleted
	{
		 get { } //Length: 60
	}

	public static JobHandle CombineDependencies(JobHandle job0, JobHandle job1) { }

	public static JobHandle CombineDependencies(NativeArray<JobHandle> jobs) { }

	public static JobHandle CombineDependencies(NativeSlice<JobHandle> jobs) { }

	private static JobHandle CombineDependenciesInternal2(ref JobHandle job0, ref JobHandle job1) { }

	private static void CombineDependenciesInternal2_Injected(ref JobHandle job0, ref JobHandle job1, out JobHandle ret) { }

	internal static JobHandle CombineDependenciesInternalPtr(void* jobs, int count) { }

	private static void CombineDependenciesInternalPtr_Injected(void* jobs, int count, out JobHandle ret) { }

	public void Complete() { }

	public bool Equals(JobHandle other) { }

	public override bool Equals(object obj) { }

	public bool get_IsCompleted() { }

	public override int GetHashCode() { }

	public static bool op_Equality(JobHandle a, JobHandle b) { }

	public static void ScheduleBatchedJobs() { }

	private static void ScheduleBatchedJobsAndComplete(ref JobHandle job) { }

	private static bool ScheduleBatchedJobsAndIsCompleted(ref JobHandle job) { }

}

