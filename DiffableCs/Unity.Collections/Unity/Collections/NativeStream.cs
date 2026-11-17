namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
public struct NativeStream : T, Func<TSource, TResult>
{
	[BurstCompile]
	private struct ConstructJob : Func<TSource, bool>
	{
		public NativeStream Container; //Field offset: 0x0
		public ReadOnly<int> ForEachCount; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	private struct ConstructJobArray : T
	{
		public NativeStream Container; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int> ForEachCountArray; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	private struct ConstructJobList : Func<TSource, bool>
	{
		public NativeStream Container; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		[ReadOnly]
		public UntypedUnsafeList* List; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	public struct SegmentSortMerge : T
	{
		[NativeDisableUnsafePtrRestriction]
		internal NativeList<T> Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute() { }

	}

	[GenerateTestsForBurstCompatibility]
	[NativeContainer]
	[NativeContainerSupportsMinMaxWriteRestriction]
	public struct Writer
	{
		private Writer m_Writer; //Field offset: 0x0

		public int ForEachCount
		{
			 get { } //Length: 4
		}

		internal Writer(ref NativeStream stream) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T Allocate() { }

		public byte* Allocate(int size) { }

		public void BeginForEachIndex(int foreachIndex) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckAllocateSize(int size) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckBeginForEachIndex(int foreachIndex) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void CheckEndForEachIndex() { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		public void PatchMinMaxRange(int foreEachIndex) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void Write(T value) { }

	}

	private UnsafeStream m_Stream; //Field offset: 0x0

	public int ForEachCount
	{
		[IsReadOnly]
		 get { } //Length: 4
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public NativeStream(int bufferCount, AllocatorHandle allocator) { }

	private static void AllocateBlock(out NativeStream stream, AllocatorHandle allocator) { }

	private void AllocateForEach(int forEachCount) { }

	public Reader AsReader() { }

	public Writer AsWriter() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[Conditional("UNITY_DOTS_DEBUG")]
	private static void CheckForEachCountGreaterThanZero(int forEachCount) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	[IsReadOnly]
	private void CheckRead() { }

	public int Count() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	[IsReadOnly]
	public int get_ForEachCount() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	internal UnsafeStream GetUnsafeStream() { }

	[IsReadOnly]
	public bool IsEmpty() { }

	public static JobHandle ScheduleConstruct(out NativeStream stream, NativeReference<int> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public static JobHandle ScheduleConstruct(out NativeStream stream, NativeArray<int> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static JobHandle ScheduleConstruct(out NativeStream stream, NativeList<T> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

}

