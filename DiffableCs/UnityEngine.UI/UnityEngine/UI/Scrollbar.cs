namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Scrollbar", 36)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[UGUIHelpURL("Scrollbar")]
public class Scrollbar : Selectable, IEnumerable<T>, T, IEnumerable<T>, T, IEnumerable<TKey>
{
	private enum Axis : int
	{
		Horizontal = null,
		Vertical = null,
	}

	public enum Direction : int
	{
		LeftToRight = null,
		RightToLeft = null,
		BottomToTop = null,
		TopToBottom = null,
	}

	public class ScrollEvent
	{

		public ScrollEvent() { }

	}

	public class ScrollRectEvent
	{

		public ScrollRectEvent() { }

	}

	[SerializeField]
	private RectTransform m_HandleRect; //Field offset: 0x100
	[SerializeField]
	private Direction m_Direction; //Field offset: 0x108
	[Range(0, 1)]
	[SerializeField]
	private float m_Value; //Field offset: 0x10C
	[Range(0, 1)]
	[SerializeField]
	private float m_Size; //Field offset: 0x110
	[Range(0, 11)]
	[SerializeField]
	private int m_NumberOfSteps; //Field offset: 0x114
	[SerializeField]
	[Space(6)]
	private ScrollEvent m_OnValueChanged; //Field offset: 0x118
	private RectTransform m_ContainerRect; //Field offset: 0x120
	private Vector2 m_Offset; //Field offset: 0x128
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x130
	private Coroutine m_PointerDownRepeat; //Field offset: 0x138
	private bool isPointerDownAndNotDragging; //Field offset: 0x140
	private bool m_DelayedUpdateVisuals; //Field offset: 0x141

	private Axis axis
	{
		 get { } //Length: 16
	}

	public Direction direction
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public RectTransform handleRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public int numberOfSteps
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public ScrollEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private bool reverseValue
	{
		 get { } //Length: 20
	}

	public float size
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	private float stepSize
	{
		 get { } //Length: 44
	}

	public float value
	{
		 get { } //Length: 168
		 set { } //Length: 8
	}

	protected Scrollbar() { }

	protected IEnumerator ClickRepeat(PointerEventData eventData) { }

	[IteratorStateMachine(typeof(<ClickRepeat>d__59))]
	protected IEnumerator ClickRepeat(Vector2 screenPosition, Camera camera) { }

	private void DoUpdateDrag(Vector2 handleCorner, float remainingSize) { }

	public override Selectable FindSelectableOnDown() { }

	public override Selectable FindSelectableOnLeft() { }

	public override Selectable FindSelectableOnRight() { }

	public override Selectable FindSelectableOnUp() { }

	private Axis get_axis() { }

	public Direction get_direction() { }

	public RectTransform get_handleRect() { }

	public int get_numberOfSteps() { }

	public ScrollEvent get_onValueChanged() { }

	private bool get_reverseValue() { }

	public float get_size() { }

	private float get_stepSize() { }

	public float get_value() { }

	public virtual void GraphicUpdateComplete() { }

	public virtual void LayoutComplete() { }

	private bool MayDrag(PointerEventData eventData) { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	protected override void OnDisable() { }

	public virtual void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	public override void OnMove(AxisEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	protected override void OnRectTransformDimensionsChange() { }

	public virtual void Rebuild(CanvasUpdate executing) { }

	private void Set(float input, bool sendCallback = null) { }

	public void set_direction(Direction value) { }

	public void set_handleRect(RectTransform value) { }

	public void set_numberOfSteps(int value) { }

	public void set_onValueChanged(ScrollEvent value) { }

	public void set_size(float value) { }

	public void set_value(float value) { }

	public void SetDirection(Direction direction, bool includeRectLayouts) { }

	public virtual void SetValueWithoutNotify(float input) { }

	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	protected virtual void Update() { }

	private void UpdateCachedReferences() { }

	private void UpdateDrag(PointerEventData eventData) { }

	private void UpdateDrag(RectTransform containerRect, Vector2 position, Camera camera) { }

	private void UpdateVisuals() { }

}

