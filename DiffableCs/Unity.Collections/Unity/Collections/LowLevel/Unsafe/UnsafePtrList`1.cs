namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
[DebuggerTypeProxy(typeof(UnsafePtrListDebugView`1))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
public struct UnsafePtrList`1 : Func<EnumMemberAttribute, string>, T, Func<Codec, bool>, T
{
	public struct Enumerator : T, Func<bool, IEnumerator>, T
	{
		internal T* m_Ptr; //Field offset: 0x0
		internal int m_Length; //Field offset: 0x0
		internal int m_Index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 20
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ParallelReader
	{
		[NativeDisableUnsafePtrRestriction]
		public readonly T** Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0

		internal ParallelReader(T** ptr, int length) { }

		public bool Contains(void* ptr) { }

		public int IndexOf(void* ptr) { }

	}

	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	public struct ReadOnly
	{
		[NativeDisableUnsafePtrRestriction]
		public readonly T** Ptr; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0

		public bool IsCreated
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		public bool IsEmpty
		{
			[IsReadOnly]
			 get { } //Length: 140
		}

		internal ReadOnly(T** ptr, int length) { }

		public bool Contains(void* ptr) { }

		[IsReadOnly]
		public bool get_IsCreated() { }

		[IsReadOnly]
		public bool get_IsEmpty() { }

		public int IndexOf(void* ptr) { }

	}

	[NativeDisableUnsafePtrRestriction]
	public readonly T** Ptr; //Field offset: 0x0
	public readonly int m_length; //Field offset: 0x0
	public readonly int m_capacity; //Field offset: 0x0
	public readonly AllocatorHandle Allocator; //Field offset: 0x0
	private readonly int padding; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 196
		 set { } //Length: 176
	}

	public bool IsCreated
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsEmpty
	{
		[IsReadOnly]
		 get { } //Length: 224
	}

	public T* Item
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 196
		 set { } //Length: 176
	}

	public UnsafePtrList`1(T** ptr, int length) { }

	public UnsafePtrList`1(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public void Add(in nint value) { }

	public void Add(void* value) { }

	public void AddNoResize(void* value) { }

	public void AddRange(UnsafePtrList<T> list) { }

	public void AddRange(void* ptr, int length) { }

	public void AddRangeNoResize(void** ptr, int count) { }

	public void AddRangeNoResize(UnsafePtrList<T> list) { }

	public ParallelReader<T> AsParallelReader() { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	public void Clear() { }

	public bool Contains(void* ptr) { }

	public static UnsafePtrList<T>* Create(T** ptr, int length) { }

	public static UnsafePtrList<T>* Create(int initialCapacity, AllocatorHandle allocator, NativeArrayOptions options = null) { }

	public static void Destroy(UnsafePtrList<T>* listData) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public T* ElementAt(int index) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public bool get_IsCreated() { }

	[IsReadOnly]
	public bool get_IsEmpty() { }

	public T* get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	public int IndexOf(void* ptr) { }

	public void InsertRangeWithBeginEnd(int begin, int end) { }

	public void RemoveAt(int index) { }

	public void RemoveAtSwapBack(int index) { }

	public void RemoveRange(int index, int count) { }

	public void RemoveRangeSwapBack(int index, int count) { }

	public void Resize(int length, NativeArrayOptions options = null) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T* value) { }

	public void set_Length(int value) { }

	public void SetCapacity(int capacity) { }

	private IEnumerator<nint> System.Collections.Generic.IEnumerable<System.IntPtr>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void TrimExcess() { }

}

