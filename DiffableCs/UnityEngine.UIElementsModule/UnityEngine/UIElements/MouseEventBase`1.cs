namespace UnityEngine.UIElements;

public abstract class MouseEventBase`1 : T, IEnumerable<DeviceRequirement>, T
{
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	private Vector2 <mousePosition>k__BackingField; //Field offset: 0x0
	private Vector2 <localMousePosition>k__BackingField; //Field offset: 0x0
	private Vector2 <mouseDelta>k__BackingField; //Field offset: 0x0
	private int <clickCount>k__BackingField; //Field offset: 0x0
	private int <button>k__BackingField; //Field offset: 0x0
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	private IPointerEvent <sourcePointerEvent>k__BackingField; //Field offset: 0x0
	private bool <recomputeTopElementUnderMouse>k__BackingField; //Field offset: 0x0
	private Nullable<Ray> <panelRay>k__BackingField; //Field offset: 0x0

	public int button
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int clickCount
	{
		 get { } //Length: 8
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
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public EventModifiers modifiers
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector2 mouseDelta
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public Vector2 mousePosition
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	internal Nullable<Ray> panelRay
	{
		 get { } //Length: 20
		 set { } //Length: 28
	}

	public int pressedButtons
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	internal bool recomputeTopElementUnderMouse
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IPointerEvent sourcePointerEvent
	{
		 get { } //Length: 8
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

	public int get_button() { }

	public int get_clickCount() { }

	public bool get_commandKey() { }

	public bool get_ctrlKey() { }

	public override IEventHandler get_currentTarget() { }

	public Vector2 get_localMousePosition() { }

	public EventModifiers get_modifiers() { }

	public Vector2 get_mouseDelta() { }

	public Vector2 get_mousePosition() { }

	internal Nullable<Ray> get_panelRay() { }

	public int get_pressedButtons() { }

	internal bool get_recomputeTopElementUnderMouse() { }

	internal IPointerEvent get_sourcePointerEvent() { }

	public static T GetPooled(IMouseEvent triggerEvent) { }

	internal static T GetPooled(IMouseEvent triggerEvent, Vector2 mousePosition) { }

	public static T GetPooled(Event systemEvent) { }

	protected static T GetPooled(IPointerEvent pointerEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

	protected void set_button(int value) { }

	protected void set_clickCount(int value) { }

	internal override void set_currentTarget(IEventHandler value) { }

	internal void set_localMousePosition(Vector2 value) { }

	protected void set_modifiers(EventModifiers value) { }

	protected void set_mouseDelta(Vector2 value) { }

	protected void set_mousePosition(Vector2 value) { }

	internal void set_panelRay(Nullable<Ray> value) { }

	protected void set_pressedButtons(int value) { }

	internal void set_recomputeTopElementUnderMouse(bool value) { }

	internal void set_sourcePointerEvent(IPointerEvent value) { }

	private IPointerEvent UnityEngine.UIElements.IMouseEventInternal.get_sourcePointerEvent() { }

	private Nullable<Ray> UnityEngine.UIElements.IPointerOrMouseEvent.get_panelRay() { }

	private Vector3 UnityEngine.UIElements.IPointerOrMouseEvent.get_position() { }

	private void UnityEngine.UIElements.IPointerOrMouseEvent.set_deltaPosition(Vector3 value) { }

}

