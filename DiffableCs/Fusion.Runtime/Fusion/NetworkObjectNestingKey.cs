namespace Fusion;

[NetworkStructWeaved(1)]
public struct NetworkObjectNestingKey : T, Action<SendAccountRecoveryEmailResult>
{
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal struct MigrationList : Action<RewardAdActivityResult>, T
	{
		private class DebuggerProxy
		{
			[DebuggerBrowsable(3)]
			public readonly NetworkObjectMeta[] Items; //Field offset: 0x10

			public DebuggerProxy(AreaOfInterestList list) { }

		}

		private int _count; //Field offset: 0x0
		public NetworkObjectMeta Head; //Field offset: 0x8

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public NetworkObjectMeta Tail
		{
			 get { } //Length: 24
		}

		public void AddFirst(NetworkObjectMeta item) { }

		public void AddLast(NetworkObjectMeta item) { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public NetworkObjectMeta get_Tail() { }

		public bool IsInListSlow(NetworkObjectMeta item) { }

		public NetworkObjectMeta Next(NetworkObjectMeta item) { }

		public NetworkObjectMeta Prev(NetworkObjectMeta item) { }

		public bool Remove(NetworkObjectMeta item) { }

		public NetworkObjectMeta RemoveFirst() { }

		public NetworkObjectMeta[] ToArray() { }

		public bool TryPeekFirst(out NetworkObjectMeta result) { }

		public bool TryRemoveFirst(out NetworkObjectMeta result) { }

		private void ValidateNodeClear(NetworkObjectMeta item) { }

		private void ValidateNodeSet(NetworkObjectMeta item) { }

	}

	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int Value; //Field offset: 0x0

	public bool IsNone
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public NetworkObjectNestingKey(int value) { }

	[IsReadOnly]
	public bool Equals(NetworkObjectNestingKey other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool get_IsNone() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[IsReadOnly]
	public override string ToString() { }

}

