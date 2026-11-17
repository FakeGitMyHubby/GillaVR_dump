namespace UnityEngine.UIElements;

[EventCategory(11)]
public abstract class FocusEventBase`1
{
	[CompilerGenerated]
	private Focusable <relatedTarget>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private FocusChangeDirection <direction>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private FocusController <focusController>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsFocusDelegated>k__BackingField; //Field offset: 0x0

	private FocusChangeDirection direction
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected FocusController focusController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private bool IsFocusDelegated
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Focusable relatedTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected FocusEventBase`1() { }

	[CompilerGenerated]
	protected FocusController get_focusController() { }

	[CompilerGenerated]
	public Focusable get_relatedTarget() { }

	public static T GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController, bool bIsFocusDelegated = null) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_direction(FocusChangeDirection value) { }

	[CompilerGenerated]
	private void set_focusController(FocusController value) { }

	[CompilerGenerated]
	private void set_IsFocusDelegated(bool value) { }

	[CompilerGenerated]
	private void set_relatedTarget(Focusable value) { }

}

