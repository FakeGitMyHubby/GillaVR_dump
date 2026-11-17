namespace UnityEngine.InputSystem.LowLevel;

internal class SelectObservable`2 : <WaitForCompletion>d__15<T>
{
	public struct Record : <GetOrLoadGlobalInstanceAsync>d__21<T>
	{
		private readonly InputStateHistory<TValue> m_Owner; //Field offset: 0x0
		private readonly int m_IndexPlusOne; //Field offset: 0x0
		private uint m_Version; //Field offset: 0x0

		public InputControl<TValue> control
		{
			 get { } //Length: 368
		}

		internal RecordHeader* header
		{
			 get { } //Length: 72
		}

		public int index
		{
			 get { } //Length: 120
		}

		public Record<TValue> next
		{
			 get { } //Length: 260
		}

		public InputStateHistory<TValue> owner
		{
			 get { } //Length: 8
		}

		public Record<TValue> previous
		{
			 get { } //Length: 248
		}

		internal int recordIndex
		{
			 get { } //Length: 12
		}

		public double time
		{
			 get { } //Length: 120
		}

		public bool valid
		{
			 get { } //Length: 100
		}

		internal Record(InputStateHistory<TValue> owner, int index) { }

		internal Record(InputStateHistory<TValue> owner, int index, RecordHeader* header) { }

		private void CheckValid() { }

		public void CopyFrom(Record<TValue> record) { }

		public override bool Equals(object obj) { }

		public bool Equals(Record<TValue> other) { }

		public InputControl<TValue> get_control() { }

		internal RecordHeader* get_header() { }

		public int get_index() { }

		public Record<TValue> get_next() { }

		public InputStateHistory<TValue> get_owner() { }

		public Record<TValue> get_previous() { }

		internal int get_recordIndex() { }

		public double get_time() { }

		public bool get_valid() { }

		public override int GetHashCode() { }

		public void* GetUnsafeExtraMemoryPtr() { }

		internal void* GetUnsafeExtraMemoryPtrUnchecked() { }

		public void* GetUnsafeMemoryPtr() { }

		internal void* GetUnsafeMemoryPtrUnchecked() { }

		public TValue ReadValue() { }

		public override string ToString() { }

	}

	private readonly IObservable<TSource> m_Source; //Field offset: 0x0
	private readonly Func<TSource, TResult> m_Filter; //Field offset: 0x0

	public SelectObservable`2(IObservable<TSource> source, Func<TSource, TResult> filter) { }

	public IDisposable Subscribe(IObserver<TResult> observer) { }

}

