namespace UnityEngine.UIElements;

public class Clickable : PointerManipulator
{
	[CompilerGenerated]
	private Action<EventBase> clickedWithEventInfo; //Field offset: 0x28
	[CompilerGenerated]
	private Action clicked; //Field offset: 0x30
	private readonly long m_Delay; //Field offset: 0x38
	private readonly long m_Interval; //Field offset: 0x40
	[CompilerGenerated]
	private bool <active>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Vector2 <lastMousePosition>k__BackingField; //Field offset: 0x4C
	private int m_ActivePointerId; //Field offset: 0x54
	private bool m_AcceptClicksIfDisabled; //Field offset: 0x58
	private IVisualElementScheduledItem m_Repeater; //Field offset: 0x60
	private IVisualElementScheduledItem m_PendingActivePseudoStateReset; //Field offset: 0x68

	public event Action clicked
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal bool acceptClicksIfDisabled
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	protected bool active
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private CallbackOptions CallbackOptions
	{
		 get { } //Length: 12
	}

	public Vector2 lastMousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Clickable(Action handler, long delay, long interval) { }

	public Clickable(Action handler) { }

	[CompilerGenerated]
	public void add_clicked(Action value) { }

	private bool ContainsPointer(int pointerId) { }

	internal bool get_acceptClicksIfDisabled() { }

	[CompilerGenerated]
	protected bool get_active() { }

	private CallbackOptions get_CallbackOptions() { }

	[CompilerGenerated]
	public Vector2 get_lastMousePosition() { }

	protected void Invoke(EventBase evt) { }

	private bool IsRepeatable() { }

	private void OnPointerCancel(PointerCancelEvent evt) { }

	private void OnPointerCaptureOut(PointerCaptureOutEvent evt) { }

	protected void OnPointerDown(PointerDownEvent evt) { }

	protected void OnPointerMove(PointerMoveEvent evt) { }

	protected void OnPointerUp(PointerUpEvent evt) { }

	private void OnTimer(TimerState timerState) { }

	protected virtual void ProcessCancelEvent(EventBase evt, int pointerId) { }

	protected virtual void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	protected virtual void ProcessMoveEvent(EventBase evt, Vector2 localPosition) { }

	protected virtual void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	protected override void RegisterCallbacksOnTarget() { }

	[CompilerGenerated]
	public void remove_clicked(Action value) { }

	private void ResetActivePseudoState() { }

	internal void set_acceptClicksIfDisabled(bool value) { }

	[CompilerGenerated]
	protected void set_active(bool value) { }

	[CompilerGenerated]
	private void set_lastMousePosition(Vector2 value) { }

	protected override void UnregisterCallbacksFromTarget() { }

}

