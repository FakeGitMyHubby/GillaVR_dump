namespace UnityEngine.Rendering;

internal static class JaggedJobRangeExtensions
{

	public static void RunParallel(T job, in NativeList<JaggedJobRange> jobRanges, JobHandle dependsOn = null) { }

	public static JobHandle Schedule(T job, in NativeList<JaggedJobRange> jobRanges, JobHandle dependsOn = null) { }

	public static JobHandle ScheduleByRef(ref T job, in NativeList<JaggedJobRange> jobRanges, JobHandle dependsOn = null) { }

}

