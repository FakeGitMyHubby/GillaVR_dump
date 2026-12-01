namespace UnityEngine.UIElements;

public abstract class BaseSlider`1 : IEnumerable<Toggle>
{
	private class ButtonClickStatus
	{
		public VisualElement m_Target; //Field offset: 0x10
		public Vector3 m_PointerDownPosition; //Field offset: 0x18
		public long m_LastPointerDownTime; //Field offset: 0x28
		public int m_ClickCount; //Field offset: 0x30

		public ButtonClickStatus() { }

		public void Reset() { }

	}

	internal static readonly BindingId lowValueProperty; //Field offset: 0x0
	public static readonly string textFieldClassName; //Field offset: 0x0
	public static readonly string draggerBorderUssClassName; //Field offset: 0x0
	public static readonly string draggerUssClassName; //Field offset: 0x0
	public static readonly string trackerUssClassName; //Field offset: 0x0
	public static readonly string dragContainerUssClassName; //Field offset: 0x0
	public static readonly string verticalVariantUssClassName; //Field offset: 0x0
	public static readonly string horizontalVariantUssClassName; //Field offset: 0x0
	public static readonly string inputUssClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string fillUssClassName; //Field offset: 0x0
	public static readonly string movableUssClassName; //Field offset: 0x0
	internal static readonly BindingId highValueProperty; //Field offset: 0x0
	internal static readonly BindingId rangeProperty; //Field offset: 0x0
	internal static readonly BindingId pageSizeProperty; //Field offset: 0x0
	internal static readonly BindingId showInputFieldProperty; //Field offset: 0x0
	internal static readonly BindingId directionProperty; //Field offset: 0x0
	internal static readonly BindingId invertedProperty; //Field offset: 0x0
	internal static readonly BindingId fillProperty; //Field offset: 0x0
	private VisualElement <fillElement>k__BackingField; //Field offset: 0x0
	private VisualElement <dragContainer>k__BackingField; //Field offset: 0x0
	private VisualElement <dragElement>k__BackingField; //Field offset: 0x0
	private VisualElement <trackElement>k__BackingField; //Field offset: 0x0
	private bool m_Inverted; //Field offset: 0x0
	private SliderDirection m_Direction; //Field offset: 0x0
	private Action<TEvent> onSetValueWithoutNotify; //Field offset: 0x0
	private Rect m_DragElementStartPos; //Field offset: 0x0
	private ClampedDragger<TEvent> <clampedDragger>k__BackingField; //Field offset: 0x0
	private bool <clamped>k__BackingField; //Field offset: 0x0
	private bool m_ShowInputField; //Field offset: 0x0
	private VisualElement <dragBorderElement>k__BackingField; //Field offset: 0x0
	private TEvent m_HighValue; //Field offset: 0x0
	private TEvent m_LowValue; //Field offset: 0x0
	private bool m_Fill; //Field offset: 0x0
	private bool m_IsEditingTextField; //Field offset: 0x0
	private float m_AdjustedPageSizeFromClick; //Field offset: 0x0
	private TextField <inputTextField>k__BackingField; //Field offset: 0x0
	private float m_PageSize; //Field offset: 0x0

	internal event Action<TEvent> onSetValueWithoutNotify
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	private protected override bool canSwitchToMixedValue
	{
		 get { } //Length: 120
	}

	internal bool clamped
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ClampedDragger<TEvent> clampedDragger
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public SliderDirection direction
	{
		 get { } //Length: 8
		 set { } //Length: 272
	}

	internal VisualElement dragBorderElement
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	internal VisualElement dragContainer
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	internal VisualElement dragElement
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public bool fill
	{
		 get { } //Length: 8
		 set { } //Length: 168
	}

	internal VisualElement fillElement
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public TEvent highValue
	{
		 get { } //Length: 8
		 set { } //Length: 220
	}

	internal TextField inputTextField
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public bool inverted
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	public TEvent lowValue
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	public virtual float pageSize
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public TEvent range
	{
		 get { } //Length: 16
	}

	public virtual bool showInputField
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	internal VisualElement trackElement
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public override TEvent value
	{
		 get { } //Length: 20
		 set { } //Length: 72
	}

	private static BaseSlider`1() { }

	internal BaseSlider`1(string label, TEvent start, TEvent end, SliderDirection direction = null, float pageSize = null) { }

	internal void add_onSetValueWithoutNotify(Action<TEvent> value) { }

	public void AdjustDragElement(float factor) { }

	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TEvent startValue) { }

	private TEvent Clamp(TEvent value, TEvent lowBound, TEvent highBound) { }

	private void ClampValue() { }

	internal virtual void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos) { }

	private void ComputeValueAndDirectionFromDrag(float sliderLength, float dragElementLength, float dragElementPos) { }

	internal abstract void ComputeValueFromKey(SliderKey<TEvent> sliderKey, bool isShift) { }

	protected override void ExecuteDefaultAction(EventBase evt) { }

	private protected override bool get_canSwitchToMixedValue() { }

	internal bool get_clamped() { }

	internal ClampedDragger<TEvent> get_clampedDragger() { }

	public SliderDirection get_direction() { }

	internal VisualElement get_dragBorderElement() { }

	internal VisualElement get_dragContainer() { }

	internal VisualElement get_dragElement() { }

	public bool get_fill() { }

	internal VisualElement get_fillElement() { }

	public TEvent get_highValue() { }

	internal TextField get_inputTextField() { }

	public bool get_inverted() { }

	public TEvent get_lowValue() { }

	public virtual float get_pageSize() { }

	public TEvent get_range() { }

	public virtual bool get_showInputField() { }

	internal VisualElement get_trackElement() { }

	public override TEvent get_value() { }

	private TEvent GetClampedValue(TEvent newValue) { }

	protected internal static float GetClosestPowerOfTen(float positiveNumber) { }

	protected override void HandleEventBubbleUp(EventBase evt) { }

	private void OnFocusIn(FocusInEvent evt) { }

	private void OnFocusOut(FocusOutEvent evt) { }

	private void OnKeyDown(KeyDownEvent evt) { }

	private void OnNavigationMove(NavigationMoveEvent evt) { }

	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	private void OnTextFieldFocusIn(FocusInEvent evt) { }

	private void OnTextFieldFocusOut(FocusOutEvent evt) { }

	private void OnTextFieldValueChange(ChangeEvent<string> evt) { }

	internal override void OnViewDataReady() { }

	internal abstract TEvent ParseStringToValue(string previousValue, string newValue) { }

	internal override void RegisterEditingCallbacks() { }

	internal void remove_onSetValueWithoutNotify(Action<TEvent> value) { }

	protected internal static float RoundToMultipleOf(float value, float roundingValue) { }

	private bool SameValues(float a, float b, float epsilon) { }

	internal void set_clamped(bool value) { }

	private void set_clampedDragger(ClampedDragger<TEvent> value) { }

	public void set_direction(SliderDirection value) { }

	private void set_dragBorderElement(VisualElement value) { }

	private void set_dragContainer(VisualElement value) { }

	private void set_dragElement(VisualElement value) { }

	public void set_fill(bool value) { }

	private void set_fillElement(VisualElement value) { }

	public void set_highValue(TEvent value) { }

	private void set_inputTextField(TextField value) { }

	public void set_inverted(bool value) { }

	public void set_lowValue(TEvent value) { }

	public virtual void set_pageSize(float value) { }

	public virtual void set_showInputField(bool value) { }

	private void set_trackElement(VisualElement value) { }

	public override void set_value(TEvent value) { }

	private void SetSliderValueFromClick() { }

	private void SetSliderValueFromDrag() { }

	public override void SetValueWithoutNotify(TEvent newValue) { }

	private TEvent SliderLerpDirectionalUnclamped(TEvent a, TEvent b, float positionInterpolant) { }

	internal abstract TEvent SliderLerpUnclamped(TEvent a, TEvent b, float interpolant) { }

	internal abstract float SliderNormalizeValue(TEvent currentValue, TEvent lowerValue, TEvent higherValue) { }

	internal abstract TEvent SliderRange() { }

	private void UnityEngine.UIElements.IValueField<TValueType>.StartDragging() { }

	private void UnityEngine.UIElements.IValueField<TValueType>.StopDragging() { }

	internal override void UnregisterEditingCallbacks() { }

	private void UpdateDragElementPosition(GeometryChangedEvent evt) { }

	private void UpdateDragElementPosition() { }

	private void UpdateFill(float normalizedValue) { }

	protected override void UpdateMixedValueContent() { }

	private void UpdateTextFieldValue() { }

	private void UpdateTextFieldVisibility() { }

}

