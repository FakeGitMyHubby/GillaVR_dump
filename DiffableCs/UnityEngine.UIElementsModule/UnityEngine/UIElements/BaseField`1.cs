namespace UnityEngine.UIElements;

public abstract class BaseField`1 : BindableElement, T, T2
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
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
	[CompilerGenerated]
	private Label <labelElement>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private DispatchMode <dispatchMode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Func<TValueType, TValueType> onValidateValue; //Field offset: 0x0
	internal Action<Expression> expressionEvaluated; //Field offset: 0x0
	[CompilerGenerated]
	private Action viewDataRestored; //Field offset: 0x0
	private VisualElement m_VisualInput; //Field offset: 0x0
	private float m_LabelBaseMinWidth; //Field offset: 0x0
	private float m_LabelExtraPadding; //Field offset: 0x0
	private float m_LabelWidthRatio; //Field offset: 0x0
	[CompilerGenerated]
	private Action <UnityEngine.UIElements.IEditableElement.editingStarted>k__BackingField; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private TValueType m_Value; //Field offset: 0x0
	[CompilerGenerated]
	private Action <UnityEngine.UIElements.IEditableElement.editingEnded>k__BackingField; //Field offset: 0x0

	internal event Action viewDataRestored
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	private protected virtual bool canSwitchToMixedValue
	{
		 get { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal DispatchMode dispatchMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CreateProperty]
	public string label
	{
		 get { } //Length: 32
		 set { } //Length: 388
	}

	public Label labelElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	protected TValueType rawValue
	{
		 get { } //Length: 8
	}

	[CreateProperty]
	public bool showMixedValue
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	private Action UnityEngine.UIElements.IEditableElement.editingEnded
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private Action UnityEngine.UIElements.IEditableElement.editingStarted
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CreateProperty]
	public virtual TValueType value
	{
		 get { } //Length: 8
		 set { } //Length: 584
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal VisualElement visualInput
	{
		 get { } //Length: 8
		 set { } //Length: 292
	}

	private static BaseField`1() { }

	protected BaseField`1(string label, VisualElement visualInput) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal BaseField`1(string label) { }

	[CompilerGenerated]
	internal void add_viewDataRestored(Action value) { }

	private void AlignLabel() { }

	private Rect ComputeTooltipRect() { }

	internal void EndEditing(EventBase e) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal virtual bool EqualsCurrentValue(TValueType v) { }

	private protected virtual bool get_canSwitchToMixedValue() { }

	[CompilerGenerated]
	internal DispatchMode get_dispatchMode() { }

	public string get_label() { }

	[CompilerGenerated]
	public Label get_labelElement() { }

	protected TValueType get_rawValue() { }

	public bool get_showMixedValue() { }

	public virtual TValueType get_value() { }

	internal VisualElement get_visualInput() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(TooltipEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	private void OnAttachToPanel(AttachToPanelEvent e) { }

	private void OnCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	private void OnDetachFromPanel(DetachFromPanelEvent e) { }

	private void OnInspectorFieldGeometryChanged(GeometryChangedEvent e) { }

	internal override void OnViewDataReady() { }

	internal virtual void RegisterEditingCallbacks() { }

	[CompilerGenerated]
	internal void remove_viewDataRestored(Action value) { }

	[CompilerGenerated]
	internal void set_dispatchMode(DispatchMode value) { }

	public void set_label(string value) { }

	[CompilerGenerated]
	private void set_labelElement(Label value) { }

	public void set_showMixedValue(bool value) { }

	public virtual void set_value(TValueType value) { }

	internal void set_visualInput(VisualElement value) { }

	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	internal void StartEditing(EventBase e) { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.IEditableElement.get_editingEnded() { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.IEditableElement.get_editingStarted() { }

	internal virtual void UnregisterEditingCallbacks() { }

	protected virtual void UpdateMixedValueContent() { }

	internal TValueType ValidatedValue(TValueType value) { }

}

