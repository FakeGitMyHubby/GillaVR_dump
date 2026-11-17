namespace Fusion;

internal struct SimulationMessageInternal_SharedModeBatchRequestStateAuthority
{
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal class List : Action<Result>, T
	{
		public enum Unit : int
		{
			Milliseconds = null,
			Ticks = null,
		}

		private int _count; //Field offset: 0x10
		public SimulationInput Head; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public SimulationInput Tail
		{
			 get { } //Length: 24
		}

		public List() { }

		public void AddFirst(SimulationInput item) { }

		public void AddLast(SimulationInput item) { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public SimulationInput get_Tail() { }

		public bool IsInListSlow(SimulationInput item) { }

		public SimulationInput Next(SimulationInput item) { }

		public SimulationInput Prev(SimulationInput item) { }

		public bool Remove(SimulationInput item) { }

		public SimulationInput RemoveFirst() { }

		public SimulationInput[] ToArray() { }

		public bool TryPeekFirst(out SimulationInput result) { }

		public bool TryRemoveFirst(out SimulationInput result) { }

		private void ValidateNodeClear(SimulationInput item) { }

		private void ValidateNodeSet(SimulationInput item) { }

	}

	public const int MAX_OBJECTS = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_ACQUIRE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_ACQUIRE = null; //Field offset: 0x0
	internal const int BYTE_OF_COUNT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF__BUFFER = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__BUFFER = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int Acquire; //Field offset: 0x0
	public int Count; //Field offset: 0x4
	[FixedBuffer(typeof(uint), 16)]
	private <_buffer>e__FixedBuffer _buffer; //Field offset: 0x8

	public Span<NetworkId> IdsAsSpan() { }

}

