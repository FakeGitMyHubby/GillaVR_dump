namespace UnityEngine.UIElements;

internal class ClampedDragger`1 : Clickable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<VisualElement> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ProcessDataSourceChangedRequests>b__29_0(VisualElement e) { }

	}

	[CompilerGenerated]
	private Action dragging; //Field offset: 0x0
	[CompilerGenerated]
	private Action draggingEnded; //Field offset: 0x0
	[CompilerGenerated]
	private DragDirection<T> <dragDirection>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private BaseSlider<T> <slider>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector2 <startMousePosition>k__BackingField; //Field offset: 0x0

	public event Action dragging
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action draggingEnded
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public Vector2 delta
	{
		 get { } //Length: 32
	}

	public DragDirection<T> dragDirection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private BaseSlider<T> slider
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector2 startMousePosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ClampedDragger`1(BaseSlider<T> slider, Action clickHandler, Action dragHandler) { }

	[CompilerGenerated]
	public void add_dragging(Action value) { }

	[CompilerGenerated]
	public void add_draggingEnded(Action value) { }

	public Vector2 get_delta() { }

	[CompilerGenerated]
	public DragDirection<T> get_dragDirection() { }

	[CompilerGenerated]
	public Vector2 get_startMousePosition() { }

	protected override void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	protected override void ProcessMoveEvent(EventBase evt, Vector2 localPosition) { }

	protected override void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[CompilerGenerated]
	public void remove_dragging(Action value) { }

	[CompilerGenerated]
	public void remove_draggingEnded(Action value) { }

	[CompilerGenerated]
	public void set_dragDirection(DragDirection<T> value) { }

	[CompilerGenerated]
	private void set_slider(BaseSlider<T> value) { }

	[CompilerGenerated]
	private void set_startMousePosition(Vector2 value) { }

}

