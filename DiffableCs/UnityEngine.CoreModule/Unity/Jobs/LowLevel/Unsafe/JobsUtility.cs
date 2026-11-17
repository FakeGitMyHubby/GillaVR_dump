namespace Unity.Jobs.LowLevel.Unsafe;

[NativeHeader("Runtime/Jobs/ScriptBindings/JobsBindings.h")]
[NativeHeader("NativeJobs/JobSystem.h")]
public static class JobsUtility
{
	public struct JobScheduleParameters
	{
		public JobHandle Dependency; //Field offset: 0x0
		public int ScheduleMode; //Field offset: 0x10
		public nint ReflectionData; //Field offset: 0x18
		public nint JobDataPtr; //Field offset: 0x20

		public JobScheduleParameters(void* i_jobData, nint i_reflectionData, JobHandle i_dependency, ScheduleMode i_scheduleMode) { }

	}

	internal struct ParallelForJobStruct`1
	{
		public delegate ExecuteJobFunction
		{

			public ExecuteJobFunction(object object, nint method) { }

			public virtual void Invoke(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		}

		internal struct ForJobStruct`1
		{
			public delegate ExecuteJobFunction
			{

				public ExecuteJobFunction(object object, nint method) { }

				public virtual void Invoke(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

			}

			internal struct JobStruct`1
			{
				internal delegate ExecuteJobFunction
				{

					public ExecuteJobFunction(object object, nint method) { }

					public virtual void Invoke(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

				}

				internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

				private static JobStruct`1() { }

				public static void Execute(ref T data, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

				[BurstDiscard]
				internal static void Initialize() { }

			}

			internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

			private static ForJobStruct`1() { }

			public static void Execute(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

			[BurstDiscard]
			internal static void Initialize() { }

		}

		internal static readonly SharedStatic<nint> jobReflectionData; //Field offset: 0x0

		private static ParallelForJobStruct`1() { }

		public static void Execute(ref T jobData, nint additionalPtr, nint bufferRangePatchData, ref JobRanges ranges, int jobIndex) { }

		[BurstDiscard]
		internal static void Initialize() { }

	}

	internal static PanicFunction_ PanicFunction; //Field offset: 0x0

	public static bool IsExecutingJob
	{
		[NativeMethod(Name = "GetIsExecutingScriptingJob", IsFreeFunction = True, IsThreadSafe = True)]
		 get { } //Length: 40
	}

	public static bool JobCompilerEnabled
	{
		[FreeFunction]
		 set { } //Length: 60
	}

	public static int JobWorkerCount
	{
		 get { } //Length: 40
	}

	public static int ThreadIndex
	{
		[BurstAuthorizedExternalMethod]
		[FreeFunction("GetJobWorkerIndex", IsThreadSafe = True)]
		 get { } //Length: 40
	}

	public static int ThreadIndexCount
	{
		[BurstAuthorizedExternalMethod]
		[FreeFunction("GetJobWorkerIndexCount", IsThreadSafe = True)]
		 get { } //Length: 40
	}

	public static nint CreateJobReflectionData(Type wrapperJobType, Type userJobType, object managedJobFunction0) { }

	[FreeFunction(ThrowsException = True, IsThreadSafe = True)]
	private static nint CreateJobReflectionData(Type wrapperJobType, Type userJobType, object managedJobFunction0, object managedJobFunction1, object managedJobFunction2) { }

	public static nint CreateJobReflectionData(Type type, object managedJobFunction0, object managedJobFunction1 = null, object managedJobFunction2 = null) { }

	[NativeMethod(Name = "GetIsExecutingScriptingJob", IsFreeFunction = True, IsThreadSafe = True)]
	public static bool get_IsExecutingJob() { }

	public static int get_JobWorkerCount() { }

	[BurstAuthorizedExternalMethod]
	[FreeFunction("GetJobWorkerIndex", IsThreadSafe = True)]
	public static int get_ThreadIndex() { }

	[BurstAuthorizedExternalMethod]
	[FreeFunction("GetJobWorkerIndexCount", IsThreadSafe = True)]
	public static int get_ThreadIndexCount() { }

	[FreeFunction("JobSystem::GetJobQueueWorkerThreadCount")]
	private static int GetJobQueueWorkerThreadCount() { }

	public static void GetJobRange(ref JobRanges ranges, int jobIndex, out int beginIndex, out int endIndex) { }

	[NativeMethod(IsFreeFunction = True, IsThreadSafe = True)]
	public static bool GetWorkStealingRange(ref JobRanges ranges, int jobIndex, out int beginIndex, out int endIndex) { }

	[RequiredByNativeCode]
	private static void InvokePanicFunction() { }

	[FreeFunction("ScheduleManagedJob", ThrowsException = True, IsThreadSafe = True)]
	public static JobHandle Schedule(ref JobScheduleParameters parameters) { }

	private static void Schedule_Injected(ref JobScheduleParameters parameters, out JobHandle ret) { }

	[FreeFunction("ScheduleManagedJobParallelFor", ThrowsException = True, IsThreadSafe = True)]
	public static JobHandle ScheduleParallelFor(ref JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount) { }

	private static void ScheduleParallelFor_Injected(ref JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount, out JobHandle ret) { }

	[FreeFunction("ScheduleManagedJobParallelForDeferArraySize", ThrowsException = True, IsThreadSafe = True)]
	public static JobHandle ScheduleParallelForDeferArraySize(ref JobScheduleParameters parameters, int innerloopBatchCount, void* listData, void* listDataAtomicSafetyHandle) { }

	private static void ScheduleParallelForDeferArraySize_Injected(ref JobScheduleParameters parameters, int innerloopBatchCount, void* listData, void* listDataAtomicSafetyHandle, out JobHandle ret) { }

	[FreeFunction("ScheduleManagedJobParallelForTransform", ThrowsException = True)]
	public static JobHandle ScheduleParallelForTransform(ref JobScheduleParameters parameters, nint transfromAccesssArray) { }

	private static void ScheduleParallelForTransform_Injected(ref JobScheduleParameters parameters, nint transfromAccesssArray, out JobHandle ret) { }

	[FreeFunction]
	public static void set_JobCompilerEnabled(bool value) { }

}

