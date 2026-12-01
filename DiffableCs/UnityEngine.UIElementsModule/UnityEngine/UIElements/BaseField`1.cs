namespace UnityEngine.UIElements;

public abstract class BaseField`1 : BindableElement, T, IEnumerable<Type>
{
	internal static readonly BindingId valueProperty; //Field offset: 0x0
	private static CustomStyleProperty<float> s_LabelExtraPaddingProperty; //Field offset: 0x0
	private static CustomStyleProperty<float> s_LabelWidthRatioProperty; //Field offset: 0x0
	protected internal static readonly PropertyName serializedPropertyCopyName; //Field offset: 0x0
	protected internal static readonly string mixedValueString; //Field offset: 0x0
	private static readonly string inspectorFieldUssClassName; //Field offset: 0x0
	public static readonly string alignedFieldUssClassName; //Field offset: 0x0
	public static readonly string mixedValueLabelUssClassName; //Field offset: 0x0
	private static CustomStyleProperty<float> s_LabelBaseMinWidthProperty; //Field offset: 0x0
	public static readonly string noLabelVariantUssClassName; //Field offset: 0x0
	public static readonly string inputUssClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x0
	internal static readonly BindingId showMixedValueProperty; //Field offset: 0x0
	internal static readonly BindingId labelProperty; //Field offset: 0x0
	public static readonly string labelDraggerVariantUssClassName; //Field offset: 0x0
	private VisualElement m_CachedInspectorElement; //Field offset: 0x0
	private VisualElement m_CachedContextWidthElement; //Field offset: 0x0
	private bool m_SkipValidation; //Field offset: 0x0
	private bool m_ShowMixedValue; //Field offset: 0x0
	private Label <labelElement>k__BackingField; //Field offset: 0x0
	private DispatchMode <dispatchMode>k__BackingField; //Field offset: 0x0
	private Func<T, T> onValidateValue; //Field offset: 0x0
	internal Action<Expression> expressionEvaluated; //Field offset: 0x0
	private Action viewDataRestored; //Field offset: 0x0
	private VisualElement m_VisualInput; //Field offset: 0x0
	private float m_LabelBaseMinWidth; //Field offset: 0x0
	private float m_LabelExtraPadding; //Field offset: 0x0
	private float m_LabelWidthRatio; //Field offset: 0x0
	private Action <UnityEngine.UIElements.IEditableElement.editingStarted>k__BackingField; //Field offset: 0x0
	private T m_Value; //Field offset: 0x0
	private Action <UnityEngine.UIElements.IEditableElement.editingEnded>k__BackingField; //Field offset: 0x0

	internal event Action viewDataRestored
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	private protected virtual bool canSwitchToMixedValue
	{
		 get { } //Length: 8
	}

	internal DispatchMode dispatchMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string label
	{
		 get { } //Length: 32
		 set { } //Length: 388
	}

	public Label labelElement
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	protected T rawValue
	{
		 get { } //Length: 8
	}

	public bool showMixedValue
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	private Action UnityEngine.UIElements.IEditableElement.editingEnded
	{
		 get { } //Length: 8
	}

	private Action UnityEngine.UIElements.IEditableElement.editingStarted
	{
		 get { } //Length: 8
	}

	public virtual T value
	{
		 get { } //Length: 8
		 set { } //Length: 584
	}

	internal VisualElement visualInput
	{
		 get { } //Length: 8
		 set { } //Length: 292
	}

	private static BaseField`1() { }

	protected BaseField`1(string label, VisualElement visualInput) { }

	internal BaseField`1(string label) { }

	internal void add_viewDataRestored(Action value) { }

	private void AlignLabel() { }

	private Rect ComputeTooltipRect() { }

	internal void EndEditing(EventBase e) { }

	internal virtual bool EqualsCurrentValue(T v) { }

	private protected virtual bool get_canSwitchToMixedValue() { }

	internal DispatchMode get_dispatchMode() { }

	public string get_label() { }

	public Label get_labelElement() { }

	protected T get_rawValue() { }

	public bool get_showMixedValue() { }

	public virtual T get_value() { }

	internal VisualElement get_visualInput() { }

	protected override void HandleEventBubbleUp(EventBase evt) { }

	private void OnAttachToPanel(AttachToPanelEvent e) { }

	private void OnCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	private void OnDetachFromPanel(DetachFromPanelEvent e) { }

	private void OnInspectorFieldGeometryChanged(GeometryChangedEvent e) { }

	internal override void OnViewDataReady() { }

	internal virtual void RegisterEditingCallbacks() { }

	internal void remove_viewDataRestored(Action value) { }

	internal void set_dispatchMode(DispatchMode value) { }

	public void set_label(string value) { }

	private void set_labelElement(Label value) { }

	public void set_showMixedValue(bool value) { }

	public virtual void set_value(T value) { }

	internal void set_visualInput(VisualElement value) { }

	public virtual void SetValueWithoutNotify(T newValue) { }

	internal void StartEditing(EventBase e) { }

	private Action UnityEngine.UIElements.IEditableElement.get_editingEnded() { }

	private Action UnityEngine.UIElements.IEditableElement.get_editingStarted() { }

	internal virtual void UnregisterEditingCallbacks() { }

	protected virtual void UpdateMixedValueContent() { }

	internal T ValidatedValue(T value) { }

}

