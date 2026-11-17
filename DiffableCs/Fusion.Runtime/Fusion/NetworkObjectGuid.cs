namespace Fusion;

[NetworkStructWeaved(4)]
public struct NetworkObjectGuid : Action<ReportItemResponse>, T, Action<ReportItemReviewResponse>
{
	public sealed class EqualityComparer : T
	{

		public EqualityComparer() { }

		public bool Equals(NetworkObjectGuid x, NetworkObjectGuid y) { }

		public int GetHashCode(NetworkObjectGuid obj) { }

	}

	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal struct List : T, Action<ReportAdActivityResult>
	{
		public delegate PriorityLevelDelegate
		{

			public PriorityLevelDelegate(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(NetworkObject networkObject, PlayerRef player, AsyncCallback callback, object object) { }

			public virtual int EndInvoke(IAsyncResult result) { }

			public virtual int Invoke(NetworkObject networkObject, PlayerRef player) { }

		}

		private int _count; //Field offset: 0x0
		public NetworkObjectConnectionData Head; //Field offset: 0x8

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public NetworkObjectConnectionData Tail
		{
			 get { } //Length: 24
		}

		public void AddFirst(NetworkObjectConnectionData item) { }

		public void AddLast(NetworkObjectConnectionData item) { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public NetworkObjectConnectionData get_Tail() { }

		public bool IsInListSlow(NetworkObjectConnectionData item) { }

		public NetworkObjectConnectionData Next(NetworkObjectConnectionData item) { }

		public NetworkObjectConnectionData Prev(NetworkObjectConnectionData item) { }

		public bool Remove(NetworkObjectConnectionData item) { }

		public NetworkObjectConnectionData RemoveFirst() { }

		public NetworkObjectConnectionData[] ToArray() { }

		public bool TryPeekFirst(out NetworkObjectConnectionData result) { }

		public bool TryRemoveFirst(out NetworkObjectConnectionData result) { }

		private void ValidateNodeClear(NetworkObjectConnectionData item) { }

		private void ValidateNodeSet(NetworkObjectConnectionData item) { }

	}

	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_GUID_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_GUID_VALUE = null; //Field offset: 0x0
	internal const int BYTE_OF__DATA0 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__DATA0 = null; //Field offset: 0x0
	internal const int BYTE_OF__DATA1 = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__DATA1 = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	[FixedBuffer(typeof(long), 2)]
	public <RawGuidValue>e__FixedBuffer RawGuidValue; //Field offset: 0x0
	private long _data0; //Field offset: 0x0
	private long _data1; //Field offset: 0x8

	public static NetworkObjectGuid Empty
	{
		 get { } //Length: 12
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public NetworkObjectGuid(string guid) { }

	public NetworkObjectGuid(long data0, long data1) { }

	public NetworkObjectGuid(byte[] guid) { }

	public NetworkObjectGuid(byte* guid) { }

	[IsReadOnly]
	public int CompareTo(NetworkObjectGuid other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(NetworkObjectGuid other) { }

	public static NetworkObjectGuid get_Empty() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(NetworkObjectGuid a, NetworkObjectGuid b) { }

	public static NetworkPrefabRef op_Explicit(NetworkObjectGuid t) { }

	public static Guid op_Implicit(NetworkObjectGuid guid) { }

	public static NetworkObjectGuid op_Implicit(Guid guid) { }

	public static bool op_Inequality(NetworkObjectGuid a, NetworkObjectGuid b) { }

	public static NetworkObjectGuid Parse(string str) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(string format) { }

	[IsReadOnly]
	public string ToUnityGuidString() { }

	public static bool TryParse(string str, out NetworkObjectGuid guid) { }

}

