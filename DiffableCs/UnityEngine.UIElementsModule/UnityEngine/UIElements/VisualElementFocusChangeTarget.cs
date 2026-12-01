namespace UnityEngine.UIElements;

internal class VisualElementFocusChangeTarget : FocusChangeDirection
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PropertyChangedEvent <.cctor>b__0_0() { }

	}

	private static readonly ObjectPool<VisualElementFocusChangeTarget> Pool; //Field offset: 0x0
	private Focusable <target>k__BackingField; //Field offset: 0x18

	public Focusable target
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static VisualElementFocusChangeTarget() { }

	public VisualElementFocusChangeTarget() { }

	internal override void ApplyTo(FocusController focusController, Focusable f) { }

	protected override void Dispose() { }

	public Focusable get_target() { }

	public static VisualElementFocusChangeTarget GetPooled(Focusable target) { }

	private void set_target(Focusable value) { }

}

