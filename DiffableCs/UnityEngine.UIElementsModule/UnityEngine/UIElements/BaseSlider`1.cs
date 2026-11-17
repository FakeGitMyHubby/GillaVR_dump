namespace UnityEngine.UIElements;

public abstract class BaseSlider`1 : T2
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
	[CompilerGenerated]
	private VisualElement <fillElement>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private VisualElement <dragContainer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private VisualElement <dragElement>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private VisualElement <trackElement>k__BackingField; //Field offset: 0x0
	private bool m_Inverted; //Field offset: 0x0
	private SliderDirection m_Direction; //Field offset: 0x0
	[CompilerGenerated]
	private Action<TValueType> onSetValueWithoutNotify; //Field offset: 0x0
	private Rect m_DragElementStartPos; //Field offset: 0x0
	[CompilerGenerated]
	private ClampedDragger<TValueType> <clampedDragger>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <clamped>k__BackingField; //Field offset: 0x0
	private bool m_ShowInputField; //Field offset: 0x0
	[CompilerGenerated]
	private VisualElement <dragBorderElement>k__BackingField; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private TValueType m_HighValue; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private TValueType m_LowValue; //Field offset: 0x0
	private bool m_Fill; //Field offset: 0x0
	private bool m_IsEditingTextField; //Field offset: 0x0
	private float m_AdjustedPageSizeFromClick; //Field offset: 0x0
	[CompilerGenerated]
	private TextField <inputTextField>k__BackingField; //Field offset: 0x0
	private float m_PageSize; //Field offset: 0x0

	internal event Action<TValueType> onSetValueWithoutNotify
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	private protected override bool canSwitchToMixedValue
	{
		 get { } //Length: 120
	}

	internal bool clamped
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal ClampedDragger<TValueType> clampedDragger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[CreateProperty]
	public SliderDirection direction
	{
		 get { } //Length: 8
		 set { } //Length: 272
	}

	internal VisualElement dragBorderElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal VisualElement dragContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal VisualElement dragElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[CreateProperty]
	public bool fill
	{
		 get { } //Length: 8
		 set { } //Length: 168
	}

	internal VisualElement fillElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[CreateProperty]
	public TValueType highValue
	{
		 get { } //Length: 8
		 set { } //Length: 220
	}

	internal TextField inputTextField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[CreateProperty]
	public bool inverted
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	[CreateProperty]
	public TValueType lowValue
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	[CreateProperty]
	public virtual float pageSize
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	[CreateProperty(ReadOnly = True)]
	public TValueType range
	{
		 get { } //Length: 16
	}

	[CreateProperty]
	public virtual bool showInputField
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	internal VisualElement trackElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override TValueType value
	{
		 get { } //Length: 20
		 set { } //Length: 72
	}

	private static BaseSlider`1() { }

	internal BaseSlider`1(string label, TValueType start, TValueType end, SliderDirection direction = null, float pageSize = null) { }

	[CompilerGenerated]
	internal void add_onSetValueWithoutNotify(Action<TValueType> value) { }

	public void AdjustDragElement(float factor) { }

	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue) { }

	private TValueType Clamp(TValueType value, TValueType lowBound, TValueType highBound) { }

	private void ClampValue() { }

	internal virtual void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos) { }

	private void ComputeValueAndDirectionFromDrag(float sliderLength, float dragElementLength, float dragElementPos) { }

	internal abstract void ComputeValueFromKey(SliderKey<TValueType> sliderKey, bool isShift) { }

	[EventInterest(0)]
	[Obsolete("ExecuteDefaultAction override has been removed because default event handling was migrated to HandleEventBubbleUp. Please use HandleEventBubbleUp.", False)]
	protected override void ExecuteDefaultAction(EventBase evt) { }

	private protected override bool get_canSwitchToMixedValue() { }

	[CompilerGenerated]
	internal bool get_clamped() { }

	[CompilerGenerated]
	internal ClampedDragger<TValueType> get_clampedDragger() { }

	public SliderDirection get_direction() { }

	[CompilerGenerated]
	internal VisualElement get_dragBorderElement() { }

	[CompilerGenerated]
	internal VisualElement get_dragContainer() { }

	[CompilerGenerated]
	internal VisualElement get_dragElement() { }

	public bool get_fill() { }

	[CompilerGenerated]
	internal VisualElement get_fillElement() { }

	public TValueType get_highValue() { }

	[CompilerGenerated]
	internal TextField get_inputTextField() { }

	public bool get_inverted() { }

	public TValueType get_lowValue() { }

	public virtual float get_pageSize() { }

	public TValueType get_range() { }

	public virtual bool get_showInputField() { }

	[CompilerGenerated]
	internal VisualElement get_trackElement() { }

	public override TValueType get_value() { }

	private TValueType GetClampedValue(TValueType newValue) { }

	protected internal static float GetClosestPowerOfTen(float positiveNumber) { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(GeometryChangedEvent)})]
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

	internal abstract TValueType ParseStringToValue(string previousValue, string newValue) { }

	internal override void RegisterEditingCallbacks() { }

	[CompilerGenerated]
	internal void remove_onSetValueWithoutNotify(Action<TValueType> value) { }

	protected internal static float RoundToMultipleOf(float value, float roundingValue) { }

	private bool SameValues(float a, float b, float epsilon) { }

	[CompilerGenerated]
	internal void set_clamped(bool value) { }

	[CompilerGenerated]
	private void set_clampedDragger(ClampedDragger<TValueType> value) { }

	public void set_direction(SliderDirection value) { }

	[CompilerGenerated]
	private void set_dragBorderElement(VisualElement value) { }

	[CompilerGenerated]
	private void set_dragContainer(VisualElement value) { }

	[CompilerGenerated]
	private void set_dragElement(VisualElement value) { }

	public void set_fill(bool value) { }

	[CompilerGenerated]
	private void set_fillElement(VisualElement value) { }

	public void set_highValue(TValueType value) { }

	[CompilerGenerated]
	private void set_inputTextField(TextField value) { }

	public void set_inverted(bool value) { }

	public void set_lowValue(TValueType value) { }

	public virtual void set_pageSize(float value) { }

	public virtual void set_showInputField(bool value) { }

	[CompilerGenerated]
	private void set_trackElement(VisualElement value) { }

	public override void set_value(TValueType value) { }

	private void SetSliderValueFromClick() { }

	private void SetSliderValueFromDrag() { }

	public override void SetValueWithoutNotify(TValueType newValue) { }

	private TValueType SliderLerpDirectionalUnclamped(TValueType a, TValueType b, float positionInterpolant) { }

	internal abstract TValueType SliderLerpUnclamped(TValueType a, TValueType b, float interpolant) { }

	internal abstract float SliderNormalizeValue(TValueType currentValue, TValueType lowerValue, TValueType higherValue) { }

	internal abstract TValueType SliderRange() { }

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

