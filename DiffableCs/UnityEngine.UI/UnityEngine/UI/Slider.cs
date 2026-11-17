namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Slider", 34)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[UGUIHelpURL("Slider")]
public class Slider : Selectable, T, IEnumerable<TResult>, T, IEnumerable<TSource>
{
	public enum Direction : int
	{
		LeftToRight = null,
		RightToLeft = null,
		BottomToTop = null,
		TopToBottom = null,
	}

	protected enum SelectionState : int
	{
		Normal = null,
		Highlighted = null,
		Pressed = null,
		Selected = null,
		Disabled = null,
	}

	public class SliderEvent
	{

		public SliderEvent() { }

	}

	[SerializeField]
	private RectTransform m_FillRect; //Field offset: 0x100
	[SerializeField]
	private RectTransform m_HandleRect; //Field offset: 0x108
	[SerializeField]
	[Space]
	private Direction m_Direction; //Field offset: 0x110
	[SerializeField]
	private float m_MinValue; //Field offset: 0x114
	[SerializeField]
	private float m_MaxValue; //Field offset: 0x118
	[SerializeField]
	private bool m_WholeNumbers; //Field offset: 0x11C
	[SerializeField]
	protected float m_Value; //Field offset: 0x120
	[SerializeField]
	[Space]
	private SliderEvent m_OnValueChanged; //Field offset: 0x128
	private Image m_FillImage; //Field offset: 0x130
	private Transform m_FillTransform; //Field offset: 0x138
	private RectTransform m_FillContainerRect; //Field offset: 0x140
	private Transform m_HandleTransform; //Field offset: 0x148
	private RectTransform m_HandleContainerRect; //Field offset: 0x150
	private Vector2 m_Offset; //Field offset: 0x158
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x160
	private bool m_DelayedUpdateVisuals; //Field offset: 0x161

	private Axis axis
	{
		 get { } //Length: 16
	}

	public Direction direction
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public RectTransform fillRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public RectTransform handleRect
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public float maxValue
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public float minValue
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public float normalizedValue
	{
		 get { } //Length: 232
		 set { } //Length: 60
	}

	public SliderEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private bool reverseValue
	{
		 get { } //Length: 20
	}

	private float stepSize
	{
		 get { } //Length: 44
	}

	public virtual float value
	{
		 get { } //Length: 160
		 set { } //Length: 20
	}

	public bool wholeNumbers
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	protected Slider() { }

	private float ClampValue(float input) { }

	public override Selectable FindSelectableOnDown() { }

	public override Selectable FindSelectableOnLeft() { }

	public override Selectable FindSelectableOnRight() { }

	public override Selectable FindSelectableOnUp() { }

	private Axis get_axis() { }

	public Direction get_direction() { }

	public RectTransform get_fillRect() { }

	public RectTransform get_handleRect() { }

	public float get_maxValue() { }

	public float get_minValue() { }

	public float get_normalizedValue() { }

	public SliderEvent get_onValueChanged() { }

	private bool get_reverseValue() { }

	private float get_stepSize() { }

	public virtual float get_value() { }

	public bool get_wholeNumbers() { }

	public virtual void GraphicUpdateComplete() { }

	public virtual void LayoutComplete() { }

	private bool MayDrag(PointerEventData eventData) { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	public virtual void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	public override void OnMove(AxisEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	protected override void OnRectTransformDimensionsChange() { }

	public virtual void Rebuild(CanvasUpdate executing) { }

	protected virtual void Set(float input, bool sendCallback = null) { }

	public void set_direction(Direction value) { }

	public void set_fillRect(RectTransform value) { }

	public void set_handleRect(RectTransform value) { }

	public void set_maxValue(float value) { }

	public void set_minValue(float value) { }

	public void set_normalizedValue(float value) { }

	public void set_onValueChanged(SliderEvent value) { }

	public virtual void set_value(float value) { }

	public void set_wholeNumbers(bool value) { }

	public void SetDirection(Direction direction, bool includeRectLayouts) { }

	public virtual void SetValueWithoutNotify(float input) { }

	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	protected virtual void Update() { }

	private void UpdateCachedReferences() { }

	private void UpdateDrag(PointerEventData eventData, Camera cam) { }

	private void UpdateVisuals() { }

}

