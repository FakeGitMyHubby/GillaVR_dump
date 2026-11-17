namespace Fusion;

[NetworkStructWeaved(1)]
public struct NetworkBool : T, Action<PlayFabError>
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	[FormerlySerializedAs("_value")]
	[SerializeField]
	public int RawValue; //Field offset: 0x0

	public NetworkBool(bool value) { }

	[IsReadOnly]
	public bool Equals(NetworkBool other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(bool b) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(bool a, NetworkBool b) { }

	public static bool op_Equality(NetworkBool a, bool b) { }

	public static bool op_Implicit(NetworkBool val) { }

	public static NetworkBool op_Implicit(bool val) { }

	public static bool op_Inequality(bool a, NetworkBool b) { }

	public static bool op_Inequality(NetworkBool a, bool b) { }

	[IsReadOnly]
	public override string ToString() { }

}

