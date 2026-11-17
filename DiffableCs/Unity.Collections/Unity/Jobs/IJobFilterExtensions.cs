namespace Unity.Jobs;

[Extension]
public static class IJobFilterExtensions
{
	public delegate ExecuteJobFunction
	{

		public ExecuteJobFunction(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ref JobWrapper<T> jobWrapper, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref JobWrapper<T> jobWrapper, ref JobRanges ranges, IAsyncResult result) { }

		public virtual void Invoke(ref JobWrapper<T> jobWrapper, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

	}


	public static void EarlyJobInit() { }

	private static nint GetReflectionData() { }

	[Extension]
	public static void RunAppend(T jobData, NativeList<int> indices, int arrayLength) { }

	[Extension]
	public static void RunAppendByRef(ref T jobData, NativeList<int> indices, int arrayLength) { }

	[Extension]
	public static void RunFilter(T jobData, NativeList<int> indices) { }

	[Extension]
	public static void RunFilterByRef(ref T jobData, NativeList<int> indices) { }

	[Extension]
	public static JobHandle ScheduleAppend(T jobData, NativeList<int> indices, int arrayLength, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleAppendByRef(ref T jobData, NativeList<int> indices, int arrayLength, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleFilter(T jobData, NativeList<int> indices, JobHandle dependsOn = null) { }

	[Extension]
	public static JobHandle ScheduleFilterByRef(ref T jobData, NativeList<int> indices, JobHandle dependsOn = null) { }

}

