namespace Fusion;

[NetworkStructWeaved(2)]
public struct NetworkBehaviourId : Action<InputEventPtr>, T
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
		[IsReadOnly]
		 get { } //Length: 108
	}

	public static NetworkBehaviourId None
	{
		 get { } //Length: 8
	}

	[IsReadOnly]
	public bool Equals(NetworkBehaviourId other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool get_IsValid() { }

	public static NetworkBehaviourId get_None() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(NetworkBehaviourId a, NetworkBehaviourId b) { }

	public static bool op_Inequality(NetworkBehaviourId a, NetworkBehaviourId b) { }

	[IsReadOnly]
	public override string ToString() { }

}

