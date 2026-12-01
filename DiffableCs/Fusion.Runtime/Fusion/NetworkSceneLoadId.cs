namespace Fusion;

public struct NetworkSceneLoadId : ImplicitPool<Entry>
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public readonly byte Value; //Field offset: 0x0

	public NetworkSceneLoadId(byte value) { }

	public bool Equals(NetworkSceneLoadId other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkSceneLoadId left, NetworkSceneLoadId right) { }

	public static NetworkSceneLoadId op_Implicit(byte value) { }

	public static bool op_Inequality(NetworkSceneLoadId left, NetworkSceneLoadId right) { }

	public override string ToString() { }

}

