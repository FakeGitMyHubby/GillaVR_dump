namespace Unity.Collections;

[DebuggerDisplay("Length = {m_Length}")]
[DebuggerTypeProxy(typeof(NativeArrayDebugView`1))]
[DefaultMember("Item")]
[NativeContainer]
[NativeContainerSupportsDeallocateOnJobCompletion]
[NativeContainerSupportsDeferredConvertListToArray]
[NativeContainerSupportsMinMaxWriteRestriction]
public struct NativeArray`1 : Action<LckResult, EchoDisableReason>, T, Action<LightCompiler, Expression>, T
{
	[ExcludeFromDocs]
	public struct Enumerator : T, Action<KeyboardNavigationOperation, EventBase>, T
	{
		private ReadOnly<T> m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0
		private T value; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 20
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public Enumerator(in ReadOnly<T> array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[ExcludeFromDocs]
	public struct Enumerator : Action<int, T>, T, Action<nint, bool>
	{
		private NativeArray<T> m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0
		private T value; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 20
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public Enumerator(ref NativeArray<T> array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	[NativeDisableUnsafePtrRestriction]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.ContentLoadModule", "UnityEngine.TilemapModule"})]
	internal void* m_Buffer; //Field offset: 0x0
	internal int m_Length; //Field offset: 0x0
	internal Allocator m_AllocatorLabel; //Field offset: 0x0

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public T Item
	{
		 get { } //Length: 80
		[WriteAccessRequired]
		 set { } //Length: 100
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public NativeArray`1(int length, Allocator allocator, NativeArrayOptions options = null) { }

	public NativeArray`1(int length, MemoryLabel label, NativeArrayOptions options = null) { }

	public NativeArray`1(T[] array, Allocator allocator) { }

	public NativeArray`1(NativeArray<T> array, Allocator allocator) { }

	private static void Allocate(int length, Allocator allocator, MemoryLabel label, out NativeArray<T> array) { }

	public ReadOnly<T> AsReadOnly() { }

	[IsReadOnly]
	public ReadOnlySpan<T> AsReadOnlySpan() { }

	[IsReadOnly]
	[WriteAccessRequired]
	public Span<T> AsSpan() { }

	public static void Copy(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length) { }

	public static void Copy(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	public static void Copy(NativeArray<T> src, T[] dst, int length) { }

	public static void Copy(NativeArray<T> src, NativeArray<T> dst, int length) { }

	public static void Copy(NativeArray<T> src, T[] dst) { }

	public static void Copy(T[] src, NativeArray<T> dst) { }

	public static void Copy(NativeArray<T> src, NativeArray<T> dst) { }

	[WriteAccessRequired]
	public void CopyFrom(T[] array) { }

	[WriteAccessRequired]
	public void CopyFrom(NativeArray<T> array) { }

	private static void CopySafe(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length) { }

	private static void CopySafe(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	private static void CopySafe(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) { }

	public void CopyTo(T[] array) { }

	[WriteAccessRequired]
	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public bool Equals(NativeArray<T> other) { }

	public override bool Equals(object obj) { }

	public bool get_IsCreated() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public NativeArray<T> GetSubArray(int start, int length) { }

	private NativeArray<U> InternalReinterpret(int length) { }

	public static bool op_Equality(NativeArray<T> left, NativeArray<T> right) { }

	public static Span<T> op_Implicit(in NativeArray<T> source) { }

	public static ReadOnlySpan<T> op_Implicit(in NativeArray<T> source) { }

	public NativeArray<U> Reinterpret() { }

	public NativeArray<U> Reinterpret(int expectedTypeSize) { }

	[WriteAccessRequired]
	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

}

