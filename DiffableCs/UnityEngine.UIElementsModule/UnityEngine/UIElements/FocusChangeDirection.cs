namespace UnityEngine.UIElements;

public class FocusChangeDirection : T
{
	[CompilerGenerated]
	private static readonly FocusChangeDirection <unspecified>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly FocusChangeDirection <none>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly FocusChangeDirection <lastValue>k__BackingField; //Field offset: 0x10
	private readonly int m_Value; //Field offset: 0x10

	protected static FocusChangeDirection lastValue
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static FocusChangeDirection none
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static FocusChangeDirection unspecified
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static FocusChangeDirection() { }

	protected FocusChangeDirection(int value) { }

	internal virtual void ApplyTo(FocusController focusController, Focusable f) { }

	protected virtual void Dispose() { }

	[CompilerGenerated]
	protected static FocusChangeDirection get_lastValue() { }

	[CompilerGenerated]
	public static FocusChangeDirection get_none() { }

	[CompilerGenerated]
	public static FocusChangeDirection get_unspecified() { }

	public static int op_Implicit(FocusChangeDirection fcd) { }

	private void System.IDisposable.Dispose() { }

}

