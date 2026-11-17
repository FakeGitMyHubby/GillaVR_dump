namespace UnityEngine.UIElements;

[EventCategory(1)]
public abstract class MouseEventBase`1 : T, T2, T
{
	[CompilerGenerated]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <mousePosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <localMousePosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <mouseDelta>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <clickCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IPointerEvent <sourcePointerEvent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <recomputeTopElementUnderMouse>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<Ray> <panelRay>k__BackingField; //Field offset: 0x0

	public int button
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public int clickCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public bool commandKey
	{
		 get { } //Length: 12
	}

	public bool ctrlKey
	{
		 get { } //Length: 12
	}

	public override IEventHandler currentTarget
	{
		 get { } //Length: 20
		internal set { } //Length: 184
	}

	public Vector2 localMousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector2 mouseDelta
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public Vector2 mousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	internal Nullable<Ray> panelRay
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 28
	}

	public int pressedButtons
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	internal bool recomputeTopElementUnderMouse
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal IPointerEvent sourcePointerEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private IPointerEvent UnityEngine.UIElements.IMouseEventInternal.sourcePointerEvent
	{
		 get { } //Length: 8
	}

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.deltaPosition
	{
		 set { } //Length: 8
	}

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.panelRay
	{
		 get { } //Length: 20
	}

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.position
	{
		 get { } //Length: 12
	}

	protected MouseEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	[CompilerGenerated]
	public int get_button() { }

	[CompilerGenerated]
	public int get_clickCount() { }

	public bool get_commandKey() { }

	public bool get_ctrlKey() { }

	public override IEventHandler get_currentTarget() { }

	[CompilerGenerated]
	public Vector2 get_localMousePosition() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	[CompilerGenerated]
	public Vector2 get_mouseDelta() { }

	[CompilerGenerated]
	public Vector2 get_mousePosition() { }

	[CompilerGenerated]
	internal Nullable<Ray> get_panelRay() { }

	[CompilerGenerated]
	public int get_pressedButtons() { }

	[CompilerGenerated]
	internal bool get_recomputeTopElementUnderMouse() { }

	[CompilerGenerated]
	internal IPointerEvent get_sourcePointerEvent() { }

	public static T GetPooled(IMouseEvent triggerEvent) { }

	internal static T GetPooled(IMouseEvent triggerEvent, Vector2 mousePosition) { }

	public static T GetPooled(Event systemEvent) { }

	protected static T GetPooled(IPointerEvent pointerEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

	[CompilerGenerated]
	protected void set_button(int value) { }

	[CompilerGenerated]
	protected void set_clickCount(int value) { }

	internal override void set_currentTarget(IEventHandler value) { }

	[CompilerGenerated]
	internal void set_localMousePosition(Vector2 value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

	[CompilerGenerated]
	protected void set_mouseDelta(Vector2 value) { }

	[CompilerGenerated]
	protected void set_mousePosition(Vector2 value) { }

	[CompilerGenerated]
	internal void set_panelRay(Nullable<Ray> value) { }

	[CompilerGenerated]
	protected void set_pressedButtons(int value) { }

	[CompilerGenerated]
	internal void set_recomputeTopElementUnderMouse(bool value) { }

	[CompilerGenerated]
	internal void set_sourcePointerEvent(IPointerEvent value) { }

	private IPointerEvent UnityEngine.UIElements.IMouseEventInternal.get_sourcePointerEvent() { }

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.get_panelRay() { }

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.get_position() { }

	private void UnityEngine.UIElements.IPointerOrMouseEvent.set_deltaPosition(Vector3 value) { }

}

