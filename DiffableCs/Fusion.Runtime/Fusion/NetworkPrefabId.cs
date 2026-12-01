namespace Fusion;

public struct NetworkPrefabId : IStyleValue<int>, T, IStyleValue<Length>, T
{
	public sealed class EqualityComparer : T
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
	public uint RawValue; //Field offset: 0x0

	public int AsIndex
	{
		 get { } //Length: 12
	}

	public bool IsNone
	{
		 get { } //Length: 16
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	public int CompareTo(NetworkPrefabId other) { }

	public bool Equals(NetworkPrefabId other) { }

	public override bool Equals(object obj) { }

	public static NetworkPrefabId FromIndex(int index) { }

	public static NetworkPrefabId FromRaw(uint value) { }

	public int get_AsIndex() { }

	public bool get_IsNone() { }

	public bool get_IsValid() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkPrefabId a, NetworkPrefabId b) { }

	public static bool op_Inequality(NetworkPrefabId a, NetworkPrefabId b) { }

	private int System.IComparable.CompareTo(object obj) { }

	public override string ToString() { }

	public string ToString(bool brackets, bool prefix) { }

}

