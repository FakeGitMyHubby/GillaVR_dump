namespace UnityEngine.Rendering;

internal struct NativeHandleAllocator
{
	internal static class ComputeRanges_000003AF$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(int workerThreadCount, int batchSizeHint, int totalLength, bool canExceedBatchSizeHint, in NativeArray<UntypedUnsafeList> sections, ref NativeList<JaggedJobRange> jobRanges) { }

	}

	private const int InvalidChunkIndex = null; //Field offset: 0x0
	private const int BitChunkSize = null; //Field offset: 0x0
	private UnsafeList<int> m_StructData; //Field offset: 0x0
	private UnsafeList<FreeBitsChunk> m_FreeBitChunksDense; //Field offset: 0x18
	private UnsafeList<int> m_FreeChunkIndicesSparse; //Field offset: 0x30

	public int allocatedCount
	{
		 get { } //Length: 156
	}

	public int freeCount
	{
		 get { } //Length: 64
		private set { } //Length: 68
	}

	public bool isValid
	{
		 get { } //Length: 68
	}

	public int length
	{
		 get { } //Length: 64
		private set { } //Length: 68
	}

	public int Allocate() { }

	public void Dispose() { }

	public void Free(int handle) { }

	public int get_allocatedCount() { }

	public int get_freeCount() { }

	public bool get_isValid() { }

	public int get_length() { }

	public void Initialize(int initialCapacity = null) { }

	private void set_freeCount(int value) { }

	private void set_length(int value) { }

	public void TrimLength() { }

	internal void TrimLengthImpl() { }

}

