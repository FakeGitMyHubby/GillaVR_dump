namespace UnityEngine.UIElements;

public abstract class FocusEventBase`1
{
	private Focusable <relatedTarget>k__BackingField; //Field offset: 0x0
	private FocusChangeDirection <direction>k__BackingField; //Field offset: 0x0
	private FocusController <focusController>k__BackingField; //Field offset: 0x0
	private bool <IsFocusDelegated>k__BackingField; //Field offset: 0x0

	private FocusChangeDirection direction
	{
		 set { } //Length: 8
	}

	protected FocusController focusController
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private bool IsFocusDelegated
	{
		 set { } //Length: 8
	}

	public Focusable relatedTarget
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected FocusEventBase`1() { }

	protected FocusController get_focusController() { }

	public Focusable get_relatedTarget() { }

	public static TEventType GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController, bool bIsFocusDelegated = null) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_direction(FocusChangeDirection value) { }

	private void set_focusController(FocusController value) { }

	private void set_IsFocusDelegated(bool value) { }

	private void set_relatedTarget(Focusable value) { }

}

