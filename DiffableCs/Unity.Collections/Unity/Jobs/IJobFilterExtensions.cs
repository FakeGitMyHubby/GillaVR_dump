namespace Unity.Jobs;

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

	public static void RunAppend(T jobData, NativeList<int> indices, int arrayLength) { }

	public static void RunAppendByRef(ref T jobData, NativeList<int> indices, int arrayLength) { }

	public static void RunFilter(T jobData, NativeList<int> indices) { }

	public static void RunFilterByRef(ref T jobData, NativeList<int> indices) { }

	public static JobHandle ScheduleAppend(T jobData, NativeList<int> indices, int arrayLength, JobHandle dependsOn = null) { }

	public static JobHandle ScheduleAppendByRef(ref T jobData, NativeList<int> indices, int arrayLength, JobHandle dependsOn = null) { }

	public static JobHandle ScheduleFilter(T jobData, NativeList<int> indices, JobHandle dependsOn = null) { }

	public static JobHandle ScheduleFilterByRef(ref T jobData, NativeList<int> indices, JobHandle dependsOn = null) { }

}

