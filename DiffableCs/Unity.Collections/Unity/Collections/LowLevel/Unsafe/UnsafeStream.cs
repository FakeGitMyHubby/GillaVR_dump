namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
public struct UnsafeStream : T, Func<Face, Face>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Data>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[BurstCompile]
	private struct ConstructJob : Func<Face, IEnumerable<Edge>>
	{
		public UnsafeStream Container; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int> Length; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	private struct ConstructJobList : T
	{
		public UnsafeStream Container; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		[ReadOnly]
		public UntypedUnsafeList* List; //Field offset: 0x20

		public void Execute() { }

	}

	[BurstCompile]
	private struct DisposeJob : Func<Expression, bool>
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

	[GenerateTestsForBurstCompatibility]
	public struct Writer
	{
		[NativeDisableUnsafePtrRestriction]
		internal Block m_BlockData; //Field offset: 0x0
		[NativeDisableUnsafePtrRestriction]
		private UnsafeStreamBlock* m_CurrentBlock; //Field offset: 0x20
		[NativeDisableUnsafePtrRestriction]
		private byte* m_CurrentPtr; //Field offset: 0x28
		[NativeDisableUnsafePtrRestriction]
		private byte* m_CurrentBlockEnd; //Field offset: 0x30
		internal int m_ForeachIndex; //Field offset: 0x38
		private int m_ElementCount; //Field offset: 0x3C
		[NativeDisableUnsafePtrRestriction]
		private UnsafeStreamBlock* m_FirstBlock; //Field offset: 0x40
		private int m_FirstOffset; //Field offset: 0x48
		private int m_NumberOfBlocks; //Field offset: 0x4C
		[NativeSetThreadIndex]
		private int m_ThreadIndex; //Field offset: 0x50

		public int ForEachCount
		{
			 get { } //Length: 36
		}

		internal Writer(ref UnsafeStream stream) { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public T Allocate() { }

		public byte* Allocate(int size) { }

		public void BeginForEachIndex(int foreachIndex) { }

		public void EndForEachIndex() { }

		public int get_ForEachCount() { }

		[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
		public void Write(T value) { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal Block m_BlockData; //Field offset: 0x0

	public int ForEachCount
	{
		[IsReadOnly]
		 get { } //Length: 36
	}

	public bool IsCreated
	{
		[IsReadOnly]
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

	[IsReadOnly]
	public int get_ForEachCount() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	internal void* GetForEachCountPtr() { }

	[IsReadOnly]
	public bool IsEmpty() { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public static JobHandle ScheduleConstruct(out UnsafeStream stream, NativeList<T> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	public static JobHandle ScheduleConstruct(out UnsafeStream stream, NativeArray<int> bufferCount, JobHandle dependency, AllocatorHandle allocator) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public NativeArray<T> ToNativeArray(AllocatorHandle allocator) { }

}

