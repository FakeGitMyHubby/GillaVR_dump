namespace Fusion;

public struct NetworkBool : IReadOnlyCollection<KeyValuePair<K, V>>, T
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int RawValue; //Field offset: 0x0

	public NetworkBool(bool value) { }

	public bool Equals(NetworkBool other) { }

	public override bool Equals(object obj) { }

	public bool Equals(bool b) { }

	public override int GetHashCode() { }

	public static bool op_Equality(bool a, NetworkBool b) { }

	public static bool op_Equality(NetworkBool a, bool b) { }

	public static bool op_Implicit(NetworkBool val) { }

	public static NetworkBool op_Implicit(bool val) { }

	public static bool op_Inequality(bool a, NetworkBool b) { }

	public static bool op_Inequality(NetworkBool a, bool b) { }

	public override string ToString() { }

}

