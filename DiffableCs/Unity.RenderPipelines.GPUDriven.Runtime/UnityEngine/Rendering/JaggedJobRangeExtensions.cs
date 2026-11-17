namespace UnityEngine.Rendering;

[Extension]
internal static class JaggedJobRangeExtensions
{

	[Extension]
	public static void RunParallel(T job, in NativeList<JaggedJobRange> jobRanges, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle Schedule(T job, in NativeList<JaggedJobRange> jobRanges, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleByRef(ref T job, in NativeList<JaggedJobRange> jobRanges, JobHandle dependsOn = null) { }

}

