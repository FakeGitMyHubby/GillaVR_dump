namespace Fusion;

internal struct ChangeTick : IProperty<BackgroundPosition>, T, IProperty<InlineStyleAccess>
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
		 get { } //Length: 100
	}

	public bool IsSimulationTick
	{
		 get { } //Length: 16
	}

	public static ChangeTick MaxValue
	{
		 get { } //Length: 8
	}

	public int CompareTo(ChangeTick other) { }

	public bool Equals(ChangeTick other) { }

	public override bool Equals(object obj) { }

	public static ChangeTick FromRaw(uint tick) { }

	public static ChangeTick FromRecvTick(Tick tick) { }

	public static ChangeTick FromSimulationTick(Tick tick) { }

	public Tick get_AsPrevSimulationTick() { }

	public bool get_IsSimulationTick() { }

	public static ChangeTick get_MaxValue() { }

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

	public override string ToString() { }

}

