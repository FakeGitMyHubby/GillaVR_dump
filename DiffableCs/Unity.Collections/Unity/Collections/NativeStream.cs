namespace Unity.Collections;

public struct NativeStream : List<ValueTuple<int, int, int, int>>, T
{
	private struct ConstructJob : T
	{
		public NativeStream Container; //Field offset: 0x0
		public ReadOnly<int> ForEachCount; //Field offset: 0x20

		public void Execute() { }

	}

	private struct ConstructJobArray : List<ValueTuple<string, ulong, int>>
	{
		public NativeStream Container; //Field offset: 0x0
		public NativeArray<int> ForEachCountArray; //Field offset: 0x20

		public void Execute() { }

	}

	private struct ConstructJobList : T
	{
		public NativeStream Container; //Field offset: 0x0
		public UntypedUnsafeList* List; //Field offset: 0x20

		public void Execute() { }

	}

	public struct SegmentSortMerge : List<ValueTuple<string, Renderer, Mesh>>
	{
		internal NativeList<T> Data; //Field offset: 0x0
		internal U Comp; //Field offset: 0x0
		internal int SegmentWidth; //Field offset: 0x0

		public void Execute() { }

	}

	public struct Writer
	{
		private Writer m_Writer; //Field offset: 0x0

		public int ForEachCount
		{
			 get { } //Length: 4
		}

		internal Writer(ref NativeStream stream) { }

		public T Allocate() { }

		public byte* Allocate(int size) { }

		public void BeginForEachIndex(int foreachIndex) { }

		private void CheckAllocateSize(int size) { }

		private void CheckBeginForEachIndex(int foreachIndex) { }

		private void CheckEndForEachIndex() { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		public void PatchMinMaxRange(int foreEachIndex) { }

		public void Write(T value) { }

	}

	private UnsafeStream m_Stream; //Field offset: 0x0

	public int ForEachCount
	{
		 get { } //Length: 4
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public NativeStream(int bufferCount, AllocatorHandle allocator) { }

	private static void AllocateBlock(out NativeStream stream, AllocatorHandle allocator) { }

	private void AllocateForEach(int forEachCount) { }

	public Reader AsReader() { }

	public Writer AsWriter() { }

	private static void CheckForEachCountGreaterThanZero(int forEachCount) { }

	private void CheckRead() { }

	public int Count() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int get_ForEachCount() { }

	public bool get_IsCreated() { }

	internal UnsafeStream GetUnsafeStream() { }

	public bool IsEmpty() { }

	public static JobHandle ScheduleConstruct(out NativeStream stream, NativeReference<int> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public static JobHandle ScheduleConstruct(out NativeStream stream, NativeArray<int> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public static JobHandle ScheduleConstruct(out NativeStream stream, NativeList<T> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public NativeArray<U> ToNativeArray(AllocatorHandle allocator) { }

}

