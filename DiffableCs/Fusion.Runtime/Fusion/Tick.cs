namespace Fusion;

[NetworkStructWeaved(1)]
public struct Tick : Action<RemoveFriendResult>, T, Action<RemoveGenericIDResult>
{
	private struct Entry
	{
		public TKey Key; //Field offset: 0x0
		public TValue Value; //Field offset: 0x0

	}

	public sealed class RelationalComparer : Action<PurchaseItemResult>
	{

		public RelationalComparer() { }

		public int Compare(Tick x, Tick y) { }

	}

	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int Raw; //Field offset: 0x0

	public int CompareTo(Tick other) { }

	[IsReadOnly]
	public bool Equals(Tick other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public Tick Next(int increment) { }

	public static bool op_Equality(Tick a, Tick b) { }

	public static uint op_Explicit(Tick value) { }

	public static bool op_GreaterThan(Tick a, Tick b) { }

	public static bool op_GreaterThanOrEqual(Tick a, Tick b) { }

	public static Tick op_Implicit(int value) { }

	public static int op_Implicit(Tick value) { }

	public static bool op_Implicit(Tick value) { }

	public static bool op_Inequality(Tick a, Tick b) { }

	public static bool op_LessThan(Tick a, Tick b) { }

	public static bool op_LessThanOrEqual(Tick a, Tick b) { }

	[IsReadOnly]
	public override string ToString() { }

}

