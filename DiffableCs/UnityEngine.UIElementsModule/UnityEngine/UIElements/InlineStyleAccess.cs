namespace UnityEngine.UIElements;

internal class InlineStyleAccess : StyleValueCollection, T2
{
	internal class PropertyBag
	{
		private class FontProperty
		{
			[CompilerGenerated]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public override string Name
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public FontProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Font GetValue(ref FontDefinition container) { }

			public override void SetValue(ref FontDefinition container, Font value) { }

		}

		internal class PropertyBag
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0
				public static Func<float, float> <>9__13_0; //Field offset: 0x8
				public static Func<float, float> <>9__13_1; //Field offset: 0x10
				public static Func<float, float> <>9__13_2; //Field offset: 0x18
				public static Func<float, float> <>9__13_3; //Field offset: 0x20
				public static Func<float, float> <>9__13_4; //Field offset: 0x28
				public static Func<float, float> <>9__13_5; //Field offset: 0x30
				public static Func<float, float> <>9__13_6; //Field offset: 0x38
				public static Func<float, float> <>9__13_7; //Field offset: 0x40
				public static Func<float, float> <>9__13_8; //Field offset: 0x48
				public static Func<float, float> <>9__13_9; //Field offset: 0x50
				public static Func<float, float> <>9__13_10; //Field offset: 0x58
				public static Func<float, float> <>9__13_11; //Field offset: 0x60
				public static Func<float, float> <>9__13_12; //Field offset: 0x68
				public static Func<float, float> <>9__13_13; //Field offset: 0x70
				public static Func<float, float> <>9__13_14; //Field offset: 0x78
				public static Func<float, float> <>9__13_15; //Field offset: 0x80
				public static Func<float, float> <>9__13_16; //Field offset: 0x88
				public static Func<float, float> <>9__13_17; //Field offset: 0x90
				public static Func<float, float> <>9__13_18; //Field offset: 0x98
				public static Func<float, float> <>9__13_19; //Field offset: 0xA0
				public static Func<float, float> <>9__13_20; //Field offset: 0xA8
				public static Func<float, float> <>9__13_21; //Field offset: 0xB0
				public static Func<float, float> <>9__13_22; //Field offset: 0xB8

				private static <>c() { }

				public <>c() { }

				internal float <ConvertTransitionFunction>b__13_0(float t) { }

				internal float <ConvertTransitionFunction>b__13_1(float t) { }

				internal float <ConvertTransitionFunction>b__13_10(float t) { }

				internal float <ConvertTransitionFunction>b__13_11(float t) { }

				internal float <ConvertTransitionFunction>b__13_12(float t) { }

				internal float <ConvertTransitionFunction>b__13_13(float t) { }

				internal float <ConvertTransitionFunction>b__13_14(float t) { }

				internal float <ConvertTransitionFunction>b__13_15(float t) { }

				internal float <ConvertTransitionFunction>b__13_16(float t) { }

				internal float <ConvertTransitionFunction>b__13_17(float t) { }

				internal float <ConvertTransitionFunction>b__13_18(float t) { }

				internal float <ConvertTransitionFunction>b__13_19(float t) { }

				internal float <ConvertTransitionFunction>b__13_2(float t) { }

				internal float <ConvertTransitionFunction>b__13_20(float t) { }

				internal float <ConvertTransitionFunction>b__13_21(float t) { }

				internal float <ConvertTransitionFunction>b__13_22(float t) { }

				internal float <ConvertTransitionFunction>b__13_3(float t) { }

				internal float <ConvertTransitionFunction>b__13_4(float t) { }

				internal float <ConvertTransitionFunction>b__13_5(float t) { }

				internal float <ConvertTransitionFunction>b__13_6(float t) { }

				internal float <ConvertTransitionFunction>b__13_7(float t) { }

				internal float <ConvertTransitionFunction>b__13_8(float t) { }

				internal float <ConvertTransitionFunction>b__13_9(float t) { }

			}


			public PropertyBag() { }

		}


		public PropertyBag() { }

	}

	private static StylePropertyReader s_StylePropertyReader; //Field offset: 0x0
	private List<StyleValueManaged> m_ValuesManaged; //Field offset: 0x18
	[CompilerGenerated]
	private VisualElement <ve>k__BackingField; //Field offset: 0x20
	private bool m_HasInlineCursor; //Field offset: 0x28
	private StyleCursor m_InlineCursor; //Field offset: 0x30
	private bool m_HasInlineTextShadow; //Field offset: 0x50
	private StyleTextShadow m_InlineTextShadow; //Field offset: 0x54
	private bool m_HasInlineTextAutoSize; //Field offset: 0x74
	private StyleTextAutoSize m_InlineTextAutoSize; //Field offset: 0x78
	private bool m_HasInlineTransformOrigin; //Field offset: 0x90
	private StyleTransformOrigin m_InlineTransformOrigin; //Field offset: 0x94
	private bool m_HasInlineTranslate; //Field offset: 0xAC
	private StyleTranslate m_InlineTranslateOperation; //Field offset: 0xB0
	private bool m_HasInlineRotate; //Field offset: 0xCC
	private StyleRotate m_InlineRotateOperation; //Field offset: 0xD0
	private bool m_HasInlineScale; //Field offset: 0xEC
	private StyleScale m_InlineScale; //Field offset: 0xF0
	private bool m_HasInlineBackgroundSize; //Field offset: 0x104
	public StyleBackgroundSize m_InlineBackgroundSize; //Field offset: 0x108
	private InlineRule m_InlineRule; //Field offset: 0x120

	public InlineRule inlineRule
	{
		 get { } //Length: 12
	}

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.alignContent
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.alignItems
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.alignSelf
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleRatio UnityEngine.UIElements.IStyle.aspectRatio
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleColor UnityEngine.UIElements.IStyle.backgroundColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleBackground UnityEngine.UIElements.IStyle.backgroundImage
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.backgroundPositionX
	{
		 get { } //Length: 12
		 set { } //Length: 64
	}

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.backgroundPositionY
	{
		 get { } //Length: 12
		 set { } //Length: 64
	}

	private StyleBackgroundRepeat UnityEngine.UIElements.IStyle.backgroundRepeat
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleBackgroundSize UnityEngine.UIElements.IStyle.backgroundSize
	{
		 get { } //Length: 88
		 set { } //Length: 184
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderBottomColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderBottomLeftRadius
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderBottomRightRadius
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderBottomWidth
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderLeftColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderLeftWidth
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderRightColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderRightWidth
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleColor UnityEngine.UIElements.IStyle.borderTopColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderTopLeftRadius
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleLength UnityEngine.UIElements.IStyle.borderTopRightRadius
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleFloat UnityEngine.UIElements.IStyle.borderTopWidth
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleLength UnityEngine.UIElements.IStyle.bottom
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleColor UnityEngine.UIElements.IStyle.color
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleCursor UnityEngine.UIElements.IStyle.cursor
	{
		 get { } //Length: 64
		 set { } //Length: 176
	}

	private StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.display
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleList<FilterFunction> UnityEngine.UIElements.IStyle.filter
	{
		 get { } //Length: 76
		 set { } //Length: 144
	}

	private StyleLength UnityEngine.UIElements.IStyle.flexBasis
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.flexDirection
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleFloat UnityEngine.UIElements.IStyle.flexGrow
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleFloat UnityEngine.UIElements.IStyle.flexShrink
	{
		 get { } //Length: 12
		 set { } //Length: 84
	}

	private StyleEnum<Wrap> UnityEngine.UIElements.IStyle.flexWrap
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleLength UnityEngine.UIElements.IStyle.fontSize
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleLength UnityEngine.UIElements.IStyle.height
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleEnum<Justify> UnityEngine.UIElements.IStyle.justifyContent
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleLength UnityEngine.UIElements.IStyle.left
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.letterSpacing
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginBottom
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginLeft
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginRight
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.marginTop
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.maxHeight
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.maxWidth
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.minHeight
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.minWidth
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleFloat UnityEngine.UIElements.IStyle.opacity
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleEnum<Overflow> UnityEngine.UIElements.IStyle.overflow
	{
		 get { } //Length: 136
		 set { } //Length: 244
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingBottom
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingLeft
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingRight
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.paddingTop
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleEnum<Position> UnityEngine.UIElements.IStyle.position
	{
		 get { } //Length: 136
		 set { } //Length: 160
	}

	private StyleLength UnityEngine.UIElements.IStyle.right
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleRotate UnityEngine.UIElements.IStyle.rotate
	{
		 get { } //Length: 76
		 set { } //Length: 184
	}

	private StyleScale UnityEngine.UIElements.IStyle.scale
	{
		 get { } //Length: 76
		 set { } //Length: 184
	}

	private StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.textOverflow
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleTextShadow UnityEngine.UIElements.IStyle.textShadow
	{
		 get { } //Length: 68
		 set { } //Length: 176
	}

	private StyleLength UnityEngine.UIElements.IStyle.top
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleTransformOrigin UnityEngine.UIElements.IStyle.transformOrigin
	{
		 get { } //Length: 76
		 set { } //Length: 184
	}

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.transitionDelay
	{
		 get { } //Length: 76
		 set { } //Length: 144
	}

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.transitionDuration
	{
		 get { } //Length: 76
		 set { } //Length: 144
	}

	private StyleList<StylePropertyName> UnityEngine.UIElements.IStyle.transitionProperty
	{
		 get { } //Length: 76
		 set { } //Length: 144
	}

	private StyleList<EasingFunction> UnityEngine.UIElements.IStyle.transitionTimingFunction
	{
		 get { } //Length: 76
		 set { } //Length: 144
	}

	private StyleTranslate UnityEngine.UIElements.IStyle.translate
	{
		 get { } //Length: 76
		 set { } //Length: 184
	}

	private StyleColor UnityEngine.UIElements.IStyle.unityBackgroundImageTintColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleEnum<EditorTextRenderingMode> UnityEngine.UIElements.IStyle.unityEditorTextRenderingMode
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleFont UnityEngine.UIElements.IStyle.unityFont
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	private StyleFontDefinition UnityEngine.UIElements.IStyle.unityFontDefinition
	{
		 get { } //Length: 52
		 set { } //Length: 196
	}

	private StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.unityFontStyleAndWeight
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleMaterialDefinition UnityEngine.UIElements.IStyle.unityMaterial
	{
		 get { } //Length: 52
		 set { } //Length: 80
	}

	private StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.unityOverflowClipBox
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleLength UnityEngine.UIElements.IStyle.unityParagraphSpacing
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceBottom
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceLeft
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceRight
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleFloat UnityEngine.UIElements.IStyle.unitySliceScale
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleInt UnityEngine.UIElements.IStyle.unitySliceTop
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleEnum<SliceType> UnityEngine.UIElements.IStyle.unitySliceType
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.unityTextAlign
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleTextAutoSize UnityEngine.UIElements.IStyle.unityTextAutoSize
	{
		 get { } //Length: 76
		 set { } //Length: 184
	}

	private StyleEnum<TextGeneratorType> UnityEngine.UIElements.IStyle.unityTextGenerator
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleColor UnityEngine.UIElements.IStyle.unityTextOutlineColor
	{
		 get { } //Length: 56
		 set { } //Length: 80
	}

	private StyleFloat UnityEngine.UIElements.IStyle.unityTextOutlineWidth
	{
		 get { } //Length: 12
		 set { } //Length: 60
	}

	private StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.unityTextOverflowPosition
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleEnum<Visibility> UnityEngine.UIElements.IStyle.visibility
	{
		 get { } //Length: 136
		 set { } //Length: 140
	}

	private StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.whiteSpace
	{
		 get { } //Length: 136
		 set { } //Length: 136
	}

	private StyleLength UnityEngine.UIElements.IStyle.width
	{
		 get { } //Length: 28
		 set { } //Length: 92
	}

	private StyleLength UnityEngine.UIElements.IStyle.wordSpacing
	{
		 get { } //Length: 28
		 set { } //Length: 68
	}

	private VisualElement ve
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static InlineStyleAccess() { }

	public InlineStyleAccess(VisualElement ve) { }

	private void ApplyFromComputedStyle(StylePropertyId id, ref ComputedStyle newStyle) { }

	public void ApplyInlineStyles(ref ComputedStyle computedStyle, StyleVariableContext variableContext) { }

	private void ApplyStyleBackgroundSize(StyleBackgroundSize backgroundSize) { }

	private void ApplyStyleCursor(StyleCursor cursor) { }

	private void ApplyStyleRotate(StyleRotate rotate) { }

	private void ApplyStyleScale(StyleScale scale) { }

	private void ApplyStyleTextAutoSize(StyleTextAutoSize textAutoSize) { }

	private void ApplyStyleTextShadow(StyleTextShadow textShadow) { }

	private void ApplyStyleTransformOrigin(StyleTransformOrigin transformOrigin) { }

	private void ApplyStyleTranslate(StyleTranslate translate) { }

	private void ApplyStyleValue(StyleValueManaged value) { }

	private void ApplyStyleValue(StyleValue value) { }

	public InlineRule get_inlineRule() { }

	[CompilerGenerated]
	private VisualElement get_ve() { }

	private StyleBackground GetStyleBackground(StylePropertyId id) { }

	public StyleFont GetStyleFont(StylePropertyId id) { }

	public StyleFontDefinition GetStyleFontDefinition(StylePropertyId id) { }

	private StyleList<T> GetStyleList(StylePropertyId id) { }

	public StyleMaterialDefinition GetStyleMaterialDefinition(StylePropertyId id) { }

	public bool IsValueSet(StylePropertyId id) { }

	private bool RemoveInlineStyle(StylePropertyId id) { }

	[CompilerGenerated]
	private void set_ve(VisualElement value) { }

	private bool SetInlineBackgroundSize(StyleBackgroundSize inlineValue) { }

	private bool SetInlineCursor(StyleCursor inlineValue) { }

	private bool SetInlineRotate(StyleRotate inlineValue) { }

	public void SetInlineRule(StyleSheet sheet, StyleRule rule, StyleVariableContext variableContext = null) { }

	private bool SetInlineScale(StyleScale inlineValue) { }

	private bool SetInlineTextAutoSize(StyleTextAutoSize inlineValue) { }

	private bool SetInlineTextShadow(StyleTextShadow inlineValue) { }

	private bool SetInlineTransformOrigin(StyleTransformOrigin inlineValue) { }

	private bool SetInlineTranslate(StyleTranslate inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleBackground inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleFont inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleMaterialDefinition inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleFontDefinition inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleRatio inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleBackgroundPosition inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleBackgroundRepeat inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleLength inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleFloat inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleInt inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleColor inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleEnum<T> inlineValue) { }

	private bool SetStyleValue(StylePropertyId id, StyleList<T> inlineValue) { }

	private void SetStyleValueManaged(StyleValueManaged value) { }

	public bool TryGetInlineBackgroundSize(ref StyleBackgroundSize value) { }

	public bool TryGetInlineCursor(ref StyleCursor value) { }

	public bool TryGetInlineRotate(ref StyleRotate value) { }

	public bool TryGetInlineScale(ref StyleScale value) { }

	public bool TryGetInlineTextAutoSize(ref StyleTextAutoSize value) { }

	public bool TryGetInlineTextShadow(ref StyleTextShadow value) { }

	public bool TryGetInlineTransformOrigin(ref StyleTransformOrigin value) { }

	public bool TryGetInlineTranslate(ref StyleTranslate value) { }

	private bool TryGetObject(StylePropertyId id, out T value, out StyleKeyword keyword) { }

	private bool TryGetStyleValueManaged(StylePropertyId id, ref StyleValueManaged value) { }

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignContent() { }

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignItems() { }

	private StyleEnum<Align> UnityEngine.UIElements.IStyle.get_alignSelf() { }

	private StyleRatio UnityEngine.UIElements.IStyle.get_aspectRatio() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_backgroundColor() { }

	private StyleBackground UnityEngine.UIElements.IStyle.get_backgroundImage() { }

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.get_backgroundPositionX() { }

	private StyleBackgroundPosition UnityEngine.UIElements.IStyle.get_backgroundPositionY() { }

	private StyleBackgroundRepeat UnityEngine.UIElements.IStyle.get_backgroundRepeat() { }

	private StyleBackgroundSize UnityEngine.UIElements.IStyle.get_backgroundSize() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderBottomColor() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderBottomLeftRadius() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderBottomRightRadius() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderBottomWidth() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderLeftColor() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderLeftWidth() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderRightColor() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderRightWidth() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_borderTopColor() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderTopLeftRadius() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_borderTopRightRadius() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_borderTopWidth() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_bottom() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_color() { }

	private StyleCursor UnityEngine.UIElements.IStyle.get_cursor() { }

	private StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.get_display() { }

	private StyleList<FilterFunction> UnityEngine.UIElements.IStyle.get_filter() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_flexBasis() { }

	private StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.get_flexDirection() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_flexGrow() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_flexShrink() { }

	private StyleEnum<Wrap> UnityEngine.UIElements.IStyle.get_flexWrap() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_fontSize() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_height() { }

	private StyleEnum<Justify> UnityEngine.UIElements.IStyle.get_justifyContent() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_left() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_letterSpacing() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginBottom() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginLeft() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginRight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_marginTop() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_maxHeight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_maxWidth() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_minHeight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_minWidth() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_opacity() { }

	private StyleEnum<Overflow> UnityEngine.UIElements.IStyle.get_overflow() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingBottom() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingLeft() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingRight() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_paddingTop() { }

	private StyleEnum<Position> UnityEngine.UIElements.IStyle.get_position() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_right() { }

	private StyleRotate UnityEngine.UIElements.IStyle.get_rotate() { }

	private StyleScale UnityEngine.UIElements.IStyle.get_scale() { }

	private StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.get_textOverflow() { }

	private StyleTextShadow UnityEngine.UIElements.IStyle.get_textShadow() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_top() { }

	private StyleTransformOrigin UnityEngine.UIElements.IStyle.get_transformOrigin() { }

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.get_transitionDelay() { }

	private StyleList<TimeValue> UnityEngine.UIElements.IStyle.get_transitionDuration() { }

	private StyleList<StylePropertyName> UnityEngine.UIElements.IStyle.get_transitionProperty() { }

	private StyleList<EasingFunction> UnityEngine.UIElements.IStyle.get_transitionTimingFunction() { }

	private StyleTranslate UnityEngine.UIElements.IStyle.get_translate() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_unityBackgroundImageTintColor() { }

	private StyleEnum<EditorTextRenderingMode> UnityEngine.UIElements.IStyle.get_unityEditorTextRenderingMode() { }

	private StyleFont UnityEngine.UIElements.IStyle.get_unityFont() { }

	private StyleFontDefinition UnityEngine.UIElements.IStyle.get_unityFontDefinition() { }

	private StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.get_unityFontStyleAndWeight() { }

	private StyleMaterialDefinition UnityEngine.UIElements.IStyle.get_unityMaterial() { }

	private StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.get_unityOverflowClipBox() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_unityParagraphSpacing() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceBottom() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceLeft() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceRight() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_unitySliceScale() { }

	private StyleInt UnityEngine.UIElements.IStyle.get_unitySliceTop() { }

	private StyleEnum<SliceType> UnityEngine.UIElements.IStyle.get_unitySliceType() { }

	private StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.get_unityTextAlign() { }

	private StyleTextAutoSize UnityEngine.UIElements.IStyle.get_unityTextAutoSize() { }

	private StyleEnum<TextGeneratorType> UnityEngine.UIElements.IStyle.get_unityTextGenerator() { }

	private StyleColor UnityEngine.UIElements.IStyle.get_unityTextOutlineColor() { }

	private StyleFloat UnityEngine.UIElements.IStyle.get_unityTextOutlineWidth() { }

	private StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.get_unityTextOverflowPosition() { }

	private StyleEnum<Visibility> UnityEngine.UIElements.IStyle.get_visibility() { }

	private StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.get_whiteSpace() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_width() { }

	private StyleLength UnityEngine.UIElements.IStyle.get_wordSpacing() { }

	private void UnityEngine.UIElements.IStyle.set_alignContent(StyleEnum<Align> value) { }

	private void UnityEngine.UIElements.IStyle.set_alignItems(StyleEnum<Align> value) { }

	private void UnityEngine.UIElements.IStyle.set_alignSelf(StyleEnum<Align> value) { }

	private void UnityEngine.UIElements.IStyle.set_aspectRatio(StyleRatio value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundImage(StyleBackground value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundPositionX(StyleBackgroundPosition value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundPositionY(StyleBackgroundPosition value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundRepeat(StyleBackgroundRepeat value) { }

	private void UnityEngine.UIElements.IStyle.set_backgroundSize(StyleBackgroundSize value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomLeftRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomRightRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderBottomWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_borderLeftColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderLeftWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_borderRightColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderRightWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopLeftRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopRightRadius(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_borderTopWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_bottom(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_color(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_cursor(StyleCursor value) { }

	private void UnityEngine.UIElements.IStyle.set_display(StyleEnum<DisplayStyle> value) { }

	private void UnityEngine.UIElements.IStyle.set_filter(StyleList<FilterFunction> value) { }

	private void UnityEngine.UIElements.IStyle.set_flexBasis(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_flexDirection(StyleEnum<FlexDirection> value) { }

	private void UnityEngine.UIElements.IStyle.set_flexGrow(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_flexShrink(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_flexWrap(StyleEnum<Wrap> value) { }

	private void UnityEngine.UIElements.IStyle.set_fontSize(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_height(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_justifyContent(StyleEnum<Justify> value) { }

	private void UnityEngine.UIElements.IStyle.set_left(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_letterSpacing(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginBottom(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginLeft(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginRight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_marginTop(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_maxHeight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_maxWidth(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_minHeight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_minWidth(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_opacity(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_overflow(StyleEnum<Overflow> value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingBottom(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingLeft(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingRight(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_paddingTop(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_position(StyleEnum<Position> value) { }

	private void UnityEngine.UIElements.IStyle.set_right(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_rotate(StyleRotate value) { }

	private void UnityEngine.UIElements.IStyle.set_scale(StyleScale value) { }

	private void UnityEngine.UIElements.IStyle.set_textOverflow(StyleEnum<TextOverflow> value) { }

	private void UnityEngine.UIElements.IStyle.set_textShadow(StyleTextShadow value) { }

	private void UnityEngine.UIElements.IStyle.set_top(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_transformOrigin(StyleTransformOrigin value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionDelay(StyleList<TimeValue> value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionDuration(StyleList<TimeValue> value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionProperty(StyleList<StylePropertyName> value) { }

	private void UnityEngine.UIElements.IStyle.set_transitionTimingFunction(StyleList<EasingFunction> value) { }

	private void UnityEngine.UIElements.IStyle.set_translate(StyleTranslate value) { }

	private void UnityEngine.UIElements.IStyle.set_unityBackgroundImageTintColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_unityEditorTextRenderingMode(StyleEnum<EditorTextRenderingMode> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityFont(StyleFont value) { }

	private void UnityEngine.UIElements.IStyle.set_unityFontDefinition(StyleFontDefinition value) { }

	private void UnityEngine.UIElements.IStyle.set_unityFontStyleAndWeight(StyleEnum<FontStyle> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityMaterial(StyleMaterialDefinition value) { }

	private void UnityEngine.UIElements.IStyle.set_unityOverflowClipBox(StyleEnum<OverflowClipBox> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityParagraphSpacing(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceBottom(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceLeft(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceRight(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceScale(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceTop(StyleInt value) { }

	private void UnityEngine.UIElements.IStyle.set_unitySliceType(StyleEnum<SliceType> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextAlign(StyleEnum<TextAnchor> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextAutoSize(StyleTextAutoSize value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextGenerator(StyleEnum<TextGeneratorType> value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextOutlineColor(StyleColor value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextOutlineWidth(StyleFloat value) { }

	private void UnityEngine.UIElements.IStyle.set_unityTextOverflowPosition(StyleEnum<TextOverflowPosition> value) { }

	private void UnityEngine.UIElements.IStyle.set_visibility(StyleEnum<Visibility> value) { }

	private void UnityEngine.UIElements.IStyle.set_whiteSpace(StyleEnum<WhiteSpace> value) { }

	private void UnityEngine.UIElements.IStyle.set_width(StyleLength value) { }

	private void UnityEngine.UIElements.IStyle.set_wordSpacing(StyleLength value) { }

}

