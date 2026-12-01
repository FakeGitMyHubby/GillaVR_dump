namespace Unity.Collections;

public struct NativeQueue`1 : T, List<ValueTuple<Rigidbody, Vector3, Vector3>>
{
	public struct Enumerator : List<ValueTuple<int, TagType, string>>, T, List<ValueTuple<Rect, Rect, VisualElement>>
	{
		internal Enumerator<TValue> m_Enumerator; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 44
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 132
		}

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct ReadOnly : List<ValueTuple<Func<bool>, Action, float>>, T
	{
		internal UnsafeParallelMultiHashMap<TKey, TValue> m_MultiHashMapData; //Field offset: 0x0

		public int Capacity
		{
			 get { } //Length: 120
		}

		public bool IsCreated
		{
			 get { } //Length: 120
		}

		public bool IsEmpty
		{
			 get { } //Length: 240
		}

		internal ReadOnly(UnsafeParallelMultiHashMap<TKey, TValue> container) { }

		private void CheckRead() { }

		public bool ContainsKey(TKey key) { }

		public int Count() { }

		public int get_Capacity() { }

		public bool get_IsCreated() { }

		public bool get_IsEmpty() { }

		public KeyValueEnumerator<TKey, TValue> GetEnumerator() { }

		public NativeArray<TKey> GetKeyArray(AllocatorHandle allocator) { }

		public NativeKeyValueArrays<TKey, TValue> GetKeyValueArrays(AllocatorHandle allocator) { }

		public NativeArray<TValue> GetValueArray(AllocatorHandle allocator) { }

		private IEnumerator<KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private void ThrowKeyNotPresent(TKey key) { }

		public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it) { }

		public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it) { }

	}

	public struct ReadOnly : T, List<ValueTuple<Rect, Rect, VisualElement>>
	{
		private ReadOnly<U> m_ReadOnly; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 44
		}

		public bool IsCreated
		{
			 get { } //Length: 52
		}

		public U Item
		{
			 get { } //Length: 72
		}

		internal ReadOnly(ref NativeQueue<U> data) { }

		private void CheckRead() { }

		public int get_Count() { }

		public bool get_IsCreated() { }

		public U get_Item(int index) { }

		public Enumerator<U> GetEnumerator() { }

		public bool IsEmpty() { }

		private IEnumerator<U> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private UnsafeQueue<T>* m_Queue; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 52
	}

	public bool IsCreated
	{
		 get { } //Length: 60
	}

	public NativeQueue`1(AllocatorHandle allocator) { }

	public ParallelWriter<T> AsParallelWriter() { }

	public ReadOnly<T> AsReadOnly() { }

	private void CheckRead() { }

	private void CheckWrite() { }

	public void Clear() { }

	public T Dequeue() { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

	public void Enqueue(T value) { }

	public int get_Count() { }

	public bool get_IsCreated() { }

	public bool IsEmpty() { }

	public T Peek() { }

	public NativeArray<T> ToArray(AllocatorHandle allocator) { }

	public bool TryDequeue(out T item) { }

}

