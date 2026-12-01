namespace Fusion;

public struct NetworkBehaviourId : T, IPropertyBag<TValue>
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_OBJECT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_OBJECT = null; //Field offset: 0x0
	internal const int BYTE_OF_BEHAVIOUR = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_BEHAVIOUR = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public NetworkId Object; //Field offset: 0x0
	public int Behaviour; //Field offset: 0x4

	public bool IsValid
	{
		 get { } //Length: 108
	}

	public static NetworkBehaviourId None
	{
		 get { } //Length: 8
	}

	public bool Equals(NetworkBehaviourId other) { }

	public override bool Equals(object obj) { }

	public bool get_IsValid() { }

	public static NetworkBehaviourId get_None() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkBehaviourId a, NetworkBehaviourId b) { }

	public static bool op_Inequality(NetworkBehaviourId a, NetworkBehaviourId b) { }

	public override string ToString() { }

}

