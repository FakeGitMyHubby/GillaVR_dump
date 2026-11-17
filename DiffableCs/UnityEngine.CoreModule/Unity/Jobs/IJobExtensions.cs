namespace Unity.Jobs;

[Extension]
public static class IJobExtensions
{
	[CompilerGenerated]
	private static class <>O
	{
		public static ExecuteJobFunction<T> <0>__Execute; //Field offset: 0x0

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	[Extension]
	public static JobHandle Schedule(T jobData, JobHandle dependsOn = null) { }

}

