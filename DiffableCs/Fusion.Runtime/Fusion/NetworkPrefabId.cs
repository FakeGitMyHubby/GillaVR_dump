namespace Fusion;

[InlineHelp]
[NetworkStructWeaved(1)]
public struct NetworkPrefabId : T, Action<SetItemModerationStateResponse>, T, Action<SetMatchmakingQueueResult>
{
	public sealed class EqualityComparer : Action<SetDataConnectionResponse>
	{

		public EqualityComparer() { }

		public bool Equals(NetworkObjectTypeId x, NetworkObjectTypeId y) { }

		public int GetHashCode(NetworkObjectTypeId obj) { }

	}

	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int MAX_INDEX = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	[FormerlySerializedAs("Value")]
	public uint RawValue; //Field offset: 0x0

	public int AsIndex
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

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

	public int CompareTo(NetworkPrefabId other) { }

	[IsReadOnly]
	public bool Equals(NetworkPrefabId other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static NetworkPrefabId FromIndex(int index) { }

	public static NetworkPrefabId FromRaw(uint value) { }

	[IsReadOnly]
	public int get_AsIndex() { }

	[IsReadOnly]
	public bool get_IsNone() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(NetworkPrefabId a, NetworkPrefabId b) { }

	public static bool op_Inequality(NetworkPrefabId a, NetworkPrefabId b) { }

	private int System.IComparable.CompareTo(object obj) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(bool brackets, bool prefix) { }

}

