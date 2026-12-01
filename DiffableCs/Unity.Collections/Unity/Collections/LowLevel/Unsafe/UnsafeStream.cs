namespace Unity.Collections.LowLevel.Unsafe;

public struct UnsafeStream : List<GillaItemNet>, T
{
	public struct <Data>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	private struct ConstructJob : T
	{
		public UnsafeStream Container; //Field offset: 0x0
		public NativeArray<int> Length; //Field offset: 0x20

		public void Execute() { }

	}

	private struct ConstructJobList : List<GillaItem>
	{
		public UnsafeStream Container; //Field offset: 0x0
		public UntypedUnsafeList* List; //Field offset: 0x20

		public void Execute() { }

	}

	private struct DisposeJob : T
	{
		public UnsafeStream Container; //Field offset: 0x0

		public void Execute() { }

	}

	public struct ReaderState
	{
		internal UnsafeStreamBlock* m_CurrentBlock; //Field offset: 0x0
		internal byte* m_CurrentPtr; //Field offset: 0x8
		internal byte* m_CurrentBlockEnd; //Field offset: 0x10
		internal int m_RemainingItemCount; //Field offset: 0x18
		internal int m_LastBlockSize; //Field offset: 0x1C

	}

	public struct Writer
	{
		internal Block m_BlockData; //Field offset: 0x0
		private UnsafeStreamBlock* m_CurrentBlock; //Field offset: 0x20
		private byte* m_CurrentPtr; //Field offset: 0x28
		private byte* m_CurrentBlockEnd; //Field offset: 0x30
		internal int m_ForeachIndex; //Field offset: 0x38
		private int m_ElementCount; //Field offset: 0x3C
		private UnsafeStreamBlock* m_FirstBlock; //Field offset: 0x40
		private int m_FirstOffset; //Field offset: 0x48
		private int m_NumberOfBlocks; //Field offset: 0x4C
		private int m_ThreadIndex; //Field offset: 0x50

		public int ForEachCount
		{
			 get { } //Length: 36
		}

		internal Writer(ref UnsafeStream stream) { }

		public T Allocate() { }

		public byte* Allocate(int size) { }

		public void BeginForEachIndex(int foreachIndex) { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		public void Write(T value) { }

	}

	internal Block m_BlockData; //Field offset: 0x0

	public int ForEachCount
	{
		 get { } //Length: 36
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public UnsafeStream(int bufferCount, AllocatorHandle allocator) { }

	internal static void AllocateBlock(out UnsafeStream stream, AllocatorHandle allocator) { }

	internal void AllocateForEach(int forEachCount) { }

	public Reader AsReader() { }

	public Writer AsWriter() { }

	public int Count() { }

	private void Deallocate() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public int get_ForEachCount() { }

	public bool get_IsCreated() { }

	internal void* GetForEachCountPtr() { }

	public bool IsEmpty() { }

	public static JobHandle ScheduleConstruct(out UnsafeStream stream, NativeList<T> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public static JobHandle ScheduleConstruct(out UnsafeStream stream, NativeArray<int> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

}

