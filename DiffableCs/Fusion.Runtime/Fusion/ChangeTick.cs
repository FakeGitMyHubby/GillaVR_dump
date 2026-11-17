namespace Fusion;

[NetworkStructWeaved(1)]
internal struct ChangeTick : T, Action<ListBuildAliasesResponse>, T
{
	public const int ALIGNMENT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public uint Raw; //Field offset: 0x0

	public Tick AsPrevSimulationTick
	{
		[IsReadOnly]
		 get { } //Length: 100
	}

	public bool IsSimulationTick
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public static ChangeTick MaxValue
	{
		 get { } //Length: 8
	}

	public int CompareTo(ChangeTick other) { }

	[IsReadOnly]
	public bool Equals(ChangeTick other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static ChangeTick FromRaw(uint tick) { }

	public static ChangeTick FromRecvTick(Tick tick) { }

	public static ChangeTick FromSimulationTick(Tick tick) { }

	[IsReadOnly]
	public Tick get_AsPrevSimulationTick() { }

	[IsReadOnly]
	public bool get_IsSimulationTick() { }

	public static ChangeTick get_MaxValue() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static ChangeTick Max(ChangeTick a, ChangeTick b) { }

	public static ChangeTick op_Addition(ChangeTick a, ChangeTick b) { }

	public static bool op_Equality(ChangeTick a, ChangeTick b) { }

	public static bool op_GreaterThan(ChangeTick a, ChangeTick b) { }

	public static bool op_GreaterThanOrEqual(ChangeTick a, ChangeTick b) { }

	public static bool op_Inequality(ChangeTick a, ChangeTick b) { }

	public static bool op_LessThan(ChangeTick a, ChangeTick b) { }

	public static bool op_LessThanOrEqual(ChangeTick a, ChangeTick b) { }

	public static ChangeTick op_Subtraction(ChangeTick a, ChangeTick b) { }

	[IsReadOnly]
	public override string ToString() { }

}

