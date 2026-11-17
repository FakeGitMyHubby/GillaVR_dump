namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct ComputedStyle
{
	public StyleDataRef<InheritedData> inheritedData; //Field offset: 0x0
	public StyleDataRef<LayoutData> layoutData; //Field offset: 0x8
	public StyleDataRef<RareData> rareData; //Field offset: 0x10
	public StyleDataRef<TransformData> transformData; //Field offset: 0x18
	public StyleDataRef<TransitionData> transitionData; //Field offset: 0x20
	public StyleDataRef<VisualData> visualData; //Field offset: 0x28
	private CustomPropertyList m_CustomProperties; //Field offset: 0x30
	public long matchingRulesHash; //Field offset: 0x38
	public float dpiScaling; //Field offset: 0x40

	public Align alignContent
	{
		 get { } //Length: 160
	}

	public Align alignItems
	{
		 get { } //Length: 160
	}

	public Align alignSelf
	{
		 get { } //Length: 160
	}

	public Ratio aspectRatio
	{
		 get { } //Length: 208
	}

	public Color backgroundColor
	{
		 get { } //Length: 120
	}

	public EntityId backgroundImage
	{
		 get { } //Length: 116
	}

	public BackgroundPosition backgroundPositionX
	{
		 get { } //Length: 124
	}

	public BackgroundPosition backgroundPositionY
	{
		 get { } //Length: 124
	}

	public BackgroundRepeat backgroundRepeat
	{
		 get { } //Length: 116
	}

	public BackgroundSize backgroundSize
	{
		 get { } //Length: 140
	}

	public Color borderBottomColor
	{
		 get { } //Length: 120
	}

	public Length borderBottomLeftRadius
	{
		 get { } //Length: 116
	}

	public Length borderBottomRightRadius
	{
		 get { } //Length: 116
	}

	public float borderBottomWidth
	{
		 get { } //Length: 208
	}

	public Color borderLeftColor
	{
		 get { } //Length: 120
	}

	public float borderLeftWidth
	{
		 get { } //Length: 208
	}

	public Color borderRightColor
	{
		 get { } //Length: 120
	}

	public float borderRightWidth
	{
		 get { } //Length: 208
	}

	public Color borderTopColor
	{
		 get { } //Length: 120
	}

	public Length borderTopLeftRadius
	{
		 get { } //Length: 116
	}

	public Length borderTopRightRadius
	{
		 get { } //Length: 116
	}

	public float borderTopWidth
	{
		 get { } //Length: 208
	}

	public Length bottom
	{
		 get { } //Length: 208
	}

	public Color color
	{
		 get { } //Length: 120
	}

	public Cursor cursor
	{
		 get { } //Length: 140
	}

	public CustomPropertyListRef customProperties
	{
		 get { } //Length: 12
	}

	public int customPropertiesCount
	{
		 get { } //Length: 40
	}

	public DisplayStyle display
	{
		 get { } //Length: 160
	}

	public ReadOnlySpan<UnmanagedFilterFunction> filter
	{
		 get { } //Length: 192
	}

	public Length flexBasis
	{
		 get { } //Length: 160
	}

	public FlexDirection flexDirection
	{
		 get { } //Length: 160
	}

	public float flexGrow
	{
		 get { } //Length: 168
	}

	public float flexShrink
	{
		 get { } //Length: 168
	}

	public Wrap flexWrap
	{
		 get { } //Length: 160
	}

	public Length fontSize
	{
		 get { } //Length: 116
	}

	public Length height
	{
		 get { } //Length: 208
	}

	public Justify justifyContent
	{
		 get { } //Length: 160
	}

	public Length left
	{
		 get { } //Length: 208
	}

	public Length letterSpacing
	{
		 get { } //Length: 116
	}

	public Length marginBottom
	{
		 get { } //Length: 208
	}

	public Length marginLeft
	{
		 get { } //Length: 208
	}

	public Length marginRight
	{
		 get { } //Length: 208
	}

	public Length marginTop
	{
		 get { } //Length: 208
	}

	public Length maxHeight
	{
		 get { } //Length: 208
	}

	public Length maxWidth
	{
		 get { } //Length: 208
	}

	public Length minHeight
	{
		 get { } //Length: 208
	}

	public Length minWidth
	{
		 get { } //Length: 208
	}

	public float opacity
	{
		 get { } //Length: 116
	}

	public OverflowInternal overflow
	{
		 get { } //Length: 160
	}

	public Length paddingBottom
	{
		 get { } //Length: 208
	}

	public Length paddingLeft
	{
		 get { } //Length: 208
	}

	public Length paddingRight
	{
		 get { } //Length: 208
	}

	public Length paddingTop
	{
		 get { } //Length: 208
	}

	public Position position
	{
		 get { } //Length: 160
	}

	public Length right
	{
		 get { } //Length: 208
	}

	public Rotate rotate
	{
		 get { } //Length: 140
	}

	public Scale scale
	{
		 get { } //Length: 120
	}

	public TextOverflow textOverflow
	{
		 get { } //Length: 116
	}

	public TextShadow textShadow
	{
		 get { } //Length: 140
	}

	public Length top
	{
		 get { } //Length: 208
	}

	public TransformOrigin transformOrigin
	{
		 get { } //Length: 140
	}

	public ReadOnlySpan<TimeValue> transitionDelay
	{
		 get { } //Length: 192
	}

	public ReadOnlySpan<TimeValue> transitionDuration
	{
		 get { } //Length: 192
	}

	public ReadOnlySpan<StylePropertyId> transitionProperty
	{
		 get { } //Length: 192
	}

	public ReadOnlySpan<EasingFunction> transitionTimingFunction
	{
		 get { } //Length: 192
	}

	public Translate translate
	{
		 get { } //Length: 140
	}

	public Color unityBackgroundImageTintColor
	{
		 get { } //Length: 120
	}

	public EditorTextRenderingMode unityEditorTextRenderingMode
	{
		 get { } //Length: 116
	}

	public EntityId unityFont
	{
		 get { } //Length: 116
	}

	public EntityId unityFontDefinition
	{
		 get { } //Length: 116
	}

	public FontStyle unityFontStyleAndWeight
	{
		 get { } //Length: 116
	}

	public UnmanagedMaterialDefinition unityMaterial
	{
		 get { } //Length: 120
	}

	public OverflowClipBox unityOverflowClipBox
	{
		 get { } //Length: 116
	}

	public Length unityParagraphSpacing
	{
		 get { } //Length: 116
	}

	public int unitySliceBottom
	{
		 get { } //Length: 116
	}

	public int unitySliceLeft
	{
		 get { } //Length: 116
	}

	public int unitySliceRight
	{
		 get { } //Length: 116
	}

	public float unitySliceScale
	{
		 get { } //Length: 116
	}

	public int unitySliceTop
	{
		 get { } //Length: 116
	}

	public SliceType unitySliceType
	{
		 get { } //Length: 116
	}

	public TextAnchor unityTextAlign
	{
		 get { } //Length: 116
	}

	public TextAutoSize unityTextAutoSize
	{
		 get { } //Length: 140
	}

	public TextGeneratorType unityTextGenerator
	{
		 get { } //Length: 116
	}

	public Color unityTextOutlineColor
	{
		 get { } //Length: 120
	}

	public float unityTextOutlineWidth
	{
		 get { } //Length: 116
	}

	public TextOverflowPosition unityTextOverflowPosition
	{
		 get { } //Length: 116
	}

	public Visibility visibility
	{
		 get { } //Length: 116
	}

	public WhiteSpace whiteSpace
	{
		 get { } //Length: 116
	}

	public Length width
	{
		 get { } //Length: 208
	}

	public Length wordSpacing
	{
		 get { } //Length: 116
	}

	public ComputedStyle Acquire() { }

	private void ApplyAllPropertyInitial() { }

	private void ApplyCustomStyleProperty(StylePropertyReader reader) { }

	public void ApplyFromComputedStyle(StylePropertyId id, ref ComputedStyle other) { }

	private bool ApplyGlobalKeyword(StylePropertyReader reader, ref ComputedStyle parentStyle) { }

	private bool ApplyGlobalKeyword(StylePropertyId id, StyleKeyword keyword, ref ComputedStyle parentStyle) { }

	public void ApplyInitialValue(StylePropertyReader reader) { }

	public void ApplyInitialValue(StylePropertyId id) { }

	public void ApplyProperties(StylePropertyReader reader, ref ComputedStyle parentStyle) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, BackgroundSize newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, BackgroundRepeat newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, BackgroundPosition newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, int newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, float newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, Length newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, Color newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, Ratio newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, EntityId newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, Translate newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, TransformOrigin newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, TextShadow newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, Rotate newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, Scale newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, MaterialDefinition newValue) { }

	public void ApplyPropertyAnimation(VisualElement ve, StylePropertyId id, List<FilterFunction> newValue) { }

	public void ApplyStyleBackgroundSize(BackgroundSize backgroundSizeValue) { }

	public void ApplyStyleCursor(Cursor cursor) { }

	public void ApplyStyleRotate(Rotate rotateValue) { }

	public void ApplyStyleScale(Scale scaleValue) { }

	public void ApplyStyleTextAutoSize(TextAutoSize st) { }

	public void ApplyStyleTextShadow(TextShadow st) { }

	public void ApplyStyleTransformOrigin(TransformOrigin st) { }

	public void ApplyStyleTranslate(Translate translateValue) { }

	public void ApplyStyleValue(StyleValue sv, ref ComputedStyle parentStyle) { }

	public void ApplyStyleValueManaged(StyleValueManaged sv, ref ComputedStyle parentStyle) { }

	public void ApplyUnsetValue(StylePropertyReader reader, ref ComputedStyle parentStyle) { }

	public void ApplyUnsetValue(StylePropertyId id, ref ComputedStyle parentStyle) { }

	public static VersionChangeType CompareChanges(ref ComputedStyle x, ref ComputedStyle y) { }

	public void CopyFrom(ref ComputedStyle other) { }

	public static ComputedStyle Create(ref ComputedStyle parentStyle) { }

	public static ComputedStyle CreateInitial() { }

	public void FinalizeApply(ref ComputedStyle parentStyle) { }

	public Align get_alignContent() { }

	public Align get_alignItems() { }

	public Align get_alignSelf() { }

	public Ratio get_aspectRatio() { }

	public Color get_backgroundColor() { }

	public EntityId get_backgroundImage() { }

	public BackgroundPosition get_backgroundPositionX() { }

	public BackgroundPosition get_backgroundPositionY() { }

	public BackgroundRepeat get_backgroundRepeat() { }

	public BackgroundSize get_backgroundSize() { }

	public Color get_borderBottomColor() { }

	public Length get_borderBottomLeftRadius() { }

	public Length get_borderBottomRightRadius() { }

	public float get_borderBottomWidth() { }

	public Color get_borderLeftColor() { }

	public float get_borderLeftWidth() { }

	public Color get_borderRightColor() { }

	public float get_borderRightWidth() { }

	public Color get_borderTopColor() { }

	public Length get_borderTopLeftRadius() { }

	public Length get_borderTopRightRadius() { }

	public float get_borderTopWidth() { }

	public Length get_bottom() { }

	public Color get_color() { }

	public Cursor get_cursor() { }

	public CustomPropertyListRef get_customProperties() { }

	public int get_customPropertiesCount() { }

	public DisplayStyle get_display() { }

	public ReadOnlySpan<UnmanagedFilterFunction> get_filter() { }

	public Length get_flexBasis() { }

	public FlexDirection get_flexDirection() { }

	public float get_flexGrow() { }

	public float get_flexShrink() { }

	public Wrap get_flexWrap() { }

	public Length get_fontSize() { }

	public Length get_height() { }

	public Justify get_justifyContent() { }

	public Length get_left() { }

	public Length get_letterSpacing() { }

	public Length get_marginBottom() { }

	public Length get_marginLeft() { }

	public Length get_marginRight() { }

	public Length get_marginTop() { }

	public Length get_maxHeight() { }

	public Length get_maxWidth() { }

	public Length get_minHeight() { }

	public Length get_minWidth() { }

	public float get_opacity() { }

	public OverflowInternal get_overflow() { }

	public Length get_paddingBottom() { }

	public Length get_paddingLeft() { }

	public Length get_paddingRight() { }

	public Length get_paddingTop() { }

	public Position get_position() { }

	public Length get_right() { }

	public Rotate get_rotate() { }

	public Scale get_scale() { }

	public TextOverflow get_textOverflow() { }

	public TextShadow get_textShadow() { }

	public Length get_top() { }

	public TransformOrigin get_transformOrigin() { }

	public ReadOnlySpan<TimeValue> get_transitionDelay() { }

	public ReadOnlySpan<TimeValue> get_transitionDuration() { }

	public ReadOnlySpan<StylePropertyId> get_transitionProperty() { }

	public ReadOnlySpan<EasingFunction> get_transitionTimingFunction() { }

	public Translate get_translate() { }

	public Color get_unityBackgroundImageTintColor() { }

	public EditorTextRenderingMode get_unityEditorTextRenderingMode() { }

	public EntityId get_unityFont() { }

	public EntityId get_unityFontDefinition() { }

	public FontStyle get_unityFontStyleAndWeight() { }

	public UnmanagedMaterialDefinition get_unityMaterial() { }

	public OverflowClipBox get_unityOverflowClipBox() { }

	public Length get_unityParagraphSpacing() { }

	public int get_unitySliceBottom() { }

	public int get_unitySliceLeft() { }

	public int get_unitySliceRight() { }

	public float get_unitySliceScale() { }

	public int get_unitySliceTop() { }

	public SliceType get_unitySliceType() { }

	public TextAnchor get_unityTextAlign() { }

	public TextAutoSize get_unityTextAutoSize() { }

	public TextGeneratorType get_unityTextGenerator() { }

	public Color get_unityTextOutlineColor() { }

	public float get_unityTextOutlineWidth() { }

	public TextOverflowPosition get_unityTextOverflowPosition() { }

	public Visibility get_visibility() { }

	public WhiteSpace get_whiteSpace() { }

	public Length get_width() { }

	public Length get_wordSpacing() { }

	public Color ReadPropertyAnimationColor(StylePropertyId id) { }

	public EntityId ReadPropertyAnimationEntityId(StylePropertyId id) { }

	public float ReadPropertyAnimationFloat(StylePropertyId id) { }

	public int ReadPropertyAnimationInt(StylePropertyId id) { }

	public Length ReadPropertyAnimationLength(StylePropertyId id) { }

	public Ratio ReadPropertyAnimationRatio(StylePropertyId id) { }

	public Rotate ReadPropertyAnimationRotate(StylePropertyId id) { }

	public Scale ReadPropertyAnimationScale(StylePropertyId id) { }

	public Translate ReadPropertyAnimationTranslate(StylePropertyId id) { }

	public void Release() { }

	private void RemoveCustomStyleProperty(StylePropertyReader reader) { }

	public void SafeRelease() { }

	public static bool StartAnimation(VisualElement element, StylePropertyId id, ref ComputedStyle oldStyle, ref ComputedStyle newStyle, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationAllProperty(VisualElement element, ref ComputedStyle oldStyle, ref ComputedStyle newStyle, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInline(VisualElement element, StylePropertyId id, ref ComputedStyle computedStyle, StyleValue sv, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineBackgroundSize(VisualElement element, ref ComputedStyle computedStyle, StyleBackgroundSize backgroundSize, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineManaged(VisualElement element, StylePropertyId id, ref ComputedStyle computedStyle, StyleValueManaged sv, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineRotate(VisualElement element, ref ComputedStyle computedStyle, StyleRotate rotate, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineScale(VisualElement element, ref ComputedStyle computedStyle, StyleScale scale, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineTextShadow(VisualElement element, ref ComputedStyle computedStyle, StyleTextShadow textShadow, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineTransformOrigin(VisualElement element, ref ComputedStyle computedStyle, StyleTransformOrigin transformOrigin, int durationMs, int delayMs, Func<float, float> easingCurve) { }

	public static bool StartAnimationInlineTranslate(VisualElement element, ref ComputedStyle computedStyle, StyleTranslate translate, int durationMs, int delayMs, Func<float, float> easingCurve) { }

}

