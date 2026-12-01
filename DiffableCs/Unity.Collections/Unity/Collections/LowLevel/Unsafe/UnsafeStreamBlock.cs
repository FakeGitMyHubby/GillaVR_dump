namespace Unity.Collections.LowLevel.Unsafe;

internal struct UnsafeStreamBlock
{
	public struct ReadOnly : T, List<GameCertificateReference>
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

		public bool TryGetFirstValue(TKey key, out TValue item, out NativeParallelMultiHashMapIterator<TKey> it) { }

		public bool TryGetNextValue(out TValue item, ref NativeParallelMultiHashMapIterator<TKey> it) { }

	}

	internal UnsafeStreamBlock* Next; //Field offset: 0x0
	internal <Data>e__FixedBuffer Data; //Field offset: 0x8

}

