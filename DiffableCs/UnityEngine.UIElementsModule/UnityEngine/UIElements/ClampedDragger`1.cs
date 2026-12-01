namespace UnityEngine.UIElements;

internal class ClampedDragger`1 : Clickable
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<VisualElement> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ProcessDataSourceChangedRequests>b__29_0(VisualElement e) { }

	}

	private Action dragging; //Field offset: 0x0
	private Action draggingEnded; //Field offset: 0x0
	private DragDirection<TValue> <dragDirection>k__BackingField; //Field offset: 0x0
	private BaseSlider<TValue> <slider>k__BackingField; //Field offset: 0x0
	private Vector2 <startMousePosition>k__BackingField; //Field offset: 0x0

	public event Action dragging
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event Action draggingEnded
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public Vector2 delta
	{
		 get { } //Length: 32
	}

	public DragDirection<TValue> dragDirection
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private BaseSlider<TValue> slider
	{
		 set { } //Length: 8
	}

	public Vector2 startMousePosition
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ClampedDragger`1(BaseSlider<TValue> slider, Action clickHandler, Action dragHandler) { }

	public void add_dragging(Action value) { }

	public void add_draggingEnded(Action value) { }

	public Vector2 get_delta() { }

	public DragDirection<TValue> get_dragDirection() { }

	public Vector2 get_startMousePosition() { }

	protected override void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	protected override void ProcessMoveEvent(EventBase evt, Vector2 localPosition) { }

	protected override void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	public void remove_dragging(Action value) { }

	public void remove_draggingEnded(Action value) { }

	public void set_dragDirection(DragDirection<TValue> value) { }

	private void set_slider(BaseSlider<TValue> value) { }

	private void set_startMousePosition(Vector2 value) { }

}

