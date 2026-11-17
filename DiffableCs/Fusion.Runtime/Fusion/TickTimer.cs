namespace Fusion;

[NetworkStructWeaved(1)]
public struct TickTimer : T
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF__TARGET = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__TARGET = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	private int _target; //Field offset: 0x0

	public bool IsRunning
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public static TickTimer None
	{
		 get { } //Length: 8
	}

	public Nullable<int> TargetTick
	{
		[IsReadOnly]
		 get { } //Length: 100
	}

	public static TickTimer CreateFromSeconds(NetworkRunner runner, float delayInSeconds) { }

	public static TickTimer CreateFromTicks(NetworkRunner runner, int ticks) { }

	public bool Expired(NetworkRunner runner) { }

	public bool ExpiredOrNotRunning(NetworkRunner runner) { }

	[IsReadOnly]
	public bool get_IsRunning() { }

	public static TickTimer get_None() { }

	[IsReadOnly]
	public Nullable<int> get_TargetTick() { }

	public Nullable<int> RemainingTicks(NetworkRunner runner) { }

	public Nullable<float> RemainingTime(NetworkRunner runner) { }

	[IsReadOnly]
	public override string ToString() { }

}

