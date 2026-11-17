namespace UnityEngine.Jobs;

[Extension]
public static class IJobParallelForTransformExtensions
{
	[CompilerGenerated]
	private static class <>O
	{
		public static ExecuteJobFunction<T> <0>__Execute; //Field offset: 0x0

	}


	private static nint GetReflectionData() { }

	[Extension]
	public static JobHandle Schedule(T jobData, TransformAccessArray transforms, JobHandle dependsOn = null) { }

}

