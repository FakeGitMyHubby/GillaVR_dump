namespace UnityEngine.InputSystem.LowLevel;

[DefaultMember("Item")]
public class InputStateHistory`1 : InputStateHistory, T, <ReceiveAsyncPrivate>d__61<TWebSocketReceiveResultGetter, TWebSocketReceiveResult>, T, <ReceiveAsyncPrivate>d__61<WebSocketReceiveResultGetter, __Canon>
{
	private struct Enumerator : T, <GetGlobalAsyncInternal>d__18<T>, T
	{
		private readonly InputStateHistory<TValue> m_History; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public Record<TValue> Current
		{
			 get { } //Length: 76
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public Enumerator(InputStateHistory<TValue> history) { }

		public void Dispose() { }

		public Record<TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct Record : <GetGlobalAsyncInternal>d__18<T>
	{
		private readonly InputStateHistory m_Owner; //Field offset: 0x0
		private readonly int m_IndexPlusOne; //Field offset: 0x8
		private uint m_Version; //Field offset: 0xC

		public InputControl control
		{
			 get { } //Length: 180
		}

		internal RecordHeader* header
		{
			 get { } //Length: 32
		}

		public int index
		{
			 get { } //Length: 60
		}

		public Record next
		{
			 get { } //Length: 156
		}

		public InputStateHistory owner
		{
			 get { } //Length: 8
		}

		public Record previous
		{
			 get { } //Length: 148
		}

		internal int recordIndex
		{
			 get { } //Length: 12
		}

		public double time
		{
			 get { } //Length: 40
		}

		public bool valid
		{
			 get { } //Length: 72
		}

		internal uint version
		{
			 get { } //Length: 8
		}

		internal Record(InputStateHistory owner, int index, RecordHeader* header) { }

		internal void CheckValid() { }

		public void CopyFrom(Record record) { }

		public bool Equals(Record other) { }

		public override bool Equals(object obj) { }

		public InputControl get_control() { }

		internal RecordHeader* get_header() { }

		public int get_index() { }

		public Record get_next() { }

		public InputStateHistory get_owner() { }

		public Record get_previous() { }

		internal int get_recordIndex() { }

		public double get_time() { }

		public bool get_valid() { }

		internal uint get_version() { }

		public override int GetHashCode() { }

		public void* GetUnsafeExtraMemoryPtr() { }

		internal void* GetUnsafeExtraMemoryPtrUnchecked() { }

		public void* GetUnsafeMemoryPtr() { }

		internal void* GetUnsafeMemoryPtrUnchecked() { }

		public TValue ReadValue() { }

		public object ReadValueAsObject() { }

		public override string ToString() { }

	}


	public Record<TValue> Item
	{
		 get { } //Length: 296
		 set { } //Length: 340
	}

	public InputStateHistory`1(Nullable<int> maxStateSizeInBytes = null) { }

	public InputStateHistory`1(InputControl<TValue> control) { }

	public InputStateHistory`1(string path) { }

	public Record<TValue> AddRecord(Record<TValue> record) { }

	protected override void Finalize() { }

	public Record<TValue> get_Item(int index) { }

	public IEnumerator<Record<TValue>> GetEnumerator() { }

	public Record<TValue> RecordStateChange(InputControl<TValue> control, TValue value, double time = null) { }

	public void set_Item(int index, Record<TValue> value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

