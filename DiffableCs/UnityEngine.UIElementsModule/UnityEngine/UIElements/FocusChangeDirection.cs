namespace UnityEngine.UIElements;

public class FocusChangeDirection : T
{
	private static readonly FocusChangeDirection <unspecified>k__BackingField; //Field offset: 0x0
	private static readonly FocusChangeDirection <none>k__BackingField; //Field offset: 0x8
	private static readonly FocusChangeDirection <lastValue>k__BackingField; //Field offset: 0x10
	private readonly int m_Value; //Field offset: 0x10

	protected static FocusChangeDirection lastValue
	{
		 get { } //Length: 88
	}

	public static FocusChangeDirection none
	{
		 get { } //Length: 88
	}

	public static FocusChangeDirection unspecified
	{
		 get { } //Length: 88
	}

	private static FocusChangeDirection() { }

	protected FocusChangeDirection(int value) { }

	internal virtual void ApplyTo(FocusController focusController, Focusable f) { }

	protected virtual void Dispose() { }

	protected static FocusChangeDirection get_lastValue() { }

	public static FocusChangeDirection get_none() { }

	public static FocusChangeDirection get_unspecified() { }

	public static int op_Implicit(FocusChangeDirection fcd) { }

	private void System.IDisposable.Dispose() { }

}

