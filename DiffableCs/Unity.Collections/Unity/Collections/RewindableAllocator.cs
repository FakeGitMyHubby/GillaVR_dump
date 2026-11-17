namespace Unity.Collections;

[BurstCompile]
public struct RewindableAllocator : Func<KeyValuePair<Edge, List<Edge>>, Edge>, T
{
	[GenerateTestsForBurstCompatibility]
	internal struct MemoryBlock : T
	{
		public const int kMaximumAlignment = null; //Field offset: 0x0
		public byte* m_pointer; //Field offset: 0x0
		public long m_bytes; //Field offset: 0x8
		public Union m_union; //Field offset: 0x10

		public MemoryBlock(long bytes) { }

		public bool Contains(nint ptr) { }

		public void Dispose() { }

		public void Rewind() { }

	}

	[DefaultMember("Item")]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct ReadOnly : T, Func<T, IEnumerable<JToken>>, T, Func<T, IEnumerable<JToken>>, T, Func<TElement, TElement>, T, Func<TEvent, TResult>, T, Func<T, string>, T, Func<TSource, string>, T, Func<TMiddle, TResult>, T, Func<TOther, T>, T
	{
		[NativeDisableUnsafePtrRestriction]
		internal UnsafeText* m_Data; //Field offset: 0x0

		public int Capacity
		{
			[IsReadOnly]
			 get { } //Length: 96
			 set { } //Length: 4
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 196
			 set { } //Length: 4
		}

		public byte Item
		{
			[IsReadOnly]
			 get { } //Length: 68
			 set { } //Length: 4
		}

		public int Length
		{
			[IsReadOnly]
			 get { } //Length: 96
			 set { } //Length: 4
		}

		[CreateProperty]
		[EditorBrowsable(1)]
		[ExcludeFromBurstCompatTesting("Returns managed string")]
		public string Value
		{
			 get { } //Length: 4
		}

		internal ReadOnly(UnsafeText* text) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		internal static void CheckNull(void* dataPtr) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[IsReadOnly]
		private void CheckRead() { }

		public void Clear() { }

		public int CompareTo(FixedString128Bytes other) { }

		public int CompareTo(FixedString32Bytes other) { }

		public int CompareTo(FixedString4096Bytes other) { }

		public int CompareTo(NativeText other) { }

		public int CompareTo(FixedString512Bytes other) { }

		public int CompareTo(FixedString64Bytes other) { }

		public int CompareTo(ReadOnly other) { }

		[ExcludeFromBurstCompatTesting("Takes managed string")]
		public int CompareTo(string other) { }

		public byte ElementAt(int index) { }

		public bool Equals(FixedString32Bytes other) { }

		public bool Equals(NativeText other) { }

		public bool Equals(ReadOnly other) { }

		[ExcludeFromBurstCompatTesting("Takes managed string")]
		public bool Equals(string other) { }

		[ExcludeFromBurstCompatTesting("Takes managed object")]
		public override bool Equals(object other) { }

		public bool Equals(FixedString128Bytes other) { }

		public bool Equals(FixedString512Bytes other) { }

		public bool Equals(FixedString4096Bytes other) { }

		public bool Equals(FixedString64Bytes other) { }

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		[Conditional("UNITY_DOTS_DEBUG")]
		private void ErrorWrite() { }

		[IsReadOnly]
		public int get_Capacity() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		[IsReadOnly]
		public byte get_Item(int index) { }

		[IsReadOnly]
		public int get_Length() { }

		public string get_Value() { }

		public Enumerator GetEnumerator() { }

		public override int GetHashCode() { }

		public byte* GetUnsafePtr() { }

		public static bool op_Equality(in ReadOnly a, in FixedString64Bytes b) { }

		public static bool op_Equality(in ReadOnly a, in FixedString4096Bytes b) { }

		public static bool op_Equality(in ReadOnly a, in FixedString512Bytes b) { }

		public static bool op_Equality(in ReadOnly a, in FixedString32Bytes b) { }

		public static bool op_Equality(in ReadOnly a, in FixedString128Bytes b) { }

		public static bool op_Inequality(in ReadOnly a, in FixedString128Bytes b) { }

		public static bool op_Inequality(in ReadOnly a, in FixedString512Bytes b) { }

		public static bool op_Inequality(in ReadOnly a, in FixedString64Bytes b) { }

		public static bool op_Inequality(in ReadOnly a, in FixedString4096Bytes b) { }

		public static bool op_Inequality(in ReadOnly a, in FixedString32Bytes b) { }

		public void set_Capacity(int value) { }

		public void set_IsEmpty(bool value) { }

		public void set_Item(int index, byte value) { }

		public void set_Length(int value) { }

		[ExcludeFromBurstCompatTesting("Returns managed string")]
		public override string ToString() { }

		public bool TryResize(int newLength, NativeArrayOptions clearOptions = null) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate Try_00000A48$PostfixBurstDelegate
	{

		public Try_00000A48$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(nint state, ref Block block, AsyncCallback unnamed_param_2, object unnamed_param_3) { }

		public virtual int EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual int Invoke(nint state, ref Block block) { }

	}

	internal struct Union
	{
		private const int currentBits = null; //Field offset: 0x0
		private const int currentOffset = null; //Field offset: 0x0
		private const long currentMask = null; //Field offset: 0x0
		private const int allocCountBits = null; //Field offset: 0x0
		private const int allocCountOffset = null; //Field offset: 0x0
		private const long allocCountMask = null; //Field offset: 0x0
		internal long m_long; //Field offset: 0x0

		internal long m_allocCount
		{
			 get { } //Length: 12
			 set { } //Length: 16
		}

		internal long m_current
		{
			 get { } //Length: 12
			 set { } //Length: 16
		}

		internal long get_m_allocCount() { }

		internal long get_m_current() { }

		internal void set_m_allocCount(long value) { }

		internal void set_m_current(long value) { }

	}

	private const int kLog2MaxMemoryBlockSize = null; //Field offset: 0x0
	private const long kMaxMemoryBlockSize = null; //Field offset: 0x0
	private const long kMinMemoryBlockSize = null; //Field offset: 0x0
	private const int kMaxNumBlocks = null; //Field offset: 0x0
	private const int kBlockBusyRewindMask = null; //Field offset: 0x0
	private const int kBlockBusyAllocateMask = null; //Field offset: 0x0
	private Spinner m_spinner; //Field offset: 0x0
	private AllocatorHandle m_handle; //Field offset: 0x4
	private UnmanagedArray<MemoryBlock> m_block; //Field offset: 0x8
	private int m_last; //Field offset: 0x18
	private int m_used; //Field offset: 0x1C
	private byte m_enableBlockFree; //Field offset: 0x20
	private byte m_reachMaxBlockSize; //Field offset: 0x21

	public int BlocksAllocated
	{
		 get { } //Length: 12
	}

	internal long BytesAllocated
	{
		 get { } //Length: 136
	}

	public bool EnableBlockFree
	{
		 get { } //Length: 16
		 set { } //Length: 8
	}

	[ExcludeFromBurstCompatTesting("Uses managed delegate")]
	public TryFunction Function
	{
		 get { } //Length: 112
	}

	public AllocatorHandle Handle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int InitialSizeInBytes
	{
		 get { } //Length: 72
	}

	public bool IsAutoDispose
	{
		 get { } //Length: 8
	}

	public bool IsCustomAllocator
	{
		 get { } //Length: 12
	}

	internal long MaxMemoryBlockSize
	{
		 get { } //Length: 8
	}

	public Allocator ToAllocator
	{
		 get { } //Length: 12
	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public NativeArray<T> AllocateNativeArray(int length) { }

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public NativeList<T> AllocateNativeList(int capacity) { }

	public void Dispose() { }

	public int get_BlocksAllocated() { }

	internal long get_BytesAllocated() { }

	public bool get_EnableBlockFree() { }

	public TryFunction get_Function() { }

	public AllocatorHandle get_Handle() { }

	public int get_InitialSizeInBytes() { }

	public bool get_IsAutoDispose() { }

	public bool get_IsCustomAllocator() { }

	internal long get_MaxMemoryBlockSize() { }

	public Allocator get_ToAllocator() { }

	public void Initialize(int initialSizeInBytes, bool enableBlockFree = null) { }

	public void Rewind() { }

	public void set_EnableBlockFree(bool value) { }

	public void set_Handle(AllocatorHandle value) { }

	public int Try(ref Block block) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(TryFunction))]
	internal static int Try(nint state, ref Block block) { }

	[BurstCompile]
	[MonoPInvokeCallback(typeof(TryFunction))]
	internal static int Try$BurstManaged(nint state, ref Block block) { }

	private int TryAllocate(ref Block block, int startIndex, int lastIndex, long alignedSize, long alignmentMask) { }

}

