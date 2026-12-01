namespace UnityEngine.UIElements.StyleSheets;

internal class StylePropertyReader
{
	public enum Unit : int
	{
		Unitless = null,
		Pixel = null,
		Percent = null,
		Second = null,
		Millisecond = null,
		Degree = null,
		Gradian = null,
		Radian = null,
		Turn = null,
	}

	internal static GetCursorIdFunction getCursorIdFunc; //Field offset: 0x0
	private List<StylePropertyValue> m_Values; //Field offset: 0x10
	private List<int> m_ValueCount; //Field offset: 0x18
	private StyleVariableResolver m_Resolver; //Field offset: 0x20
	private StyleSheet m_Sheet; //Field offset: 0x28
	private StyleProperty[] m_Properties; //Field offset: 0x30
	private int <m_CurrentValueIndex>k__BackingField; //Field offset: 0x38
	private int m_CurrentPropertyIndex; //Field offset: 0x3C
	private StyleProperty <property>k__BackingField; //Field offset: 0x40
	private StylePropertyId <propertyId>k__BackingField; //Field offset: 0x48
	private int <valueCount>k__BackingField; //Field offset: 0x4C
	private float <dpiScaling>k__BackingField; //Field offset: 0x50

	public float dpiScaling
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private int m_CurrentValueIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StyleProperty property
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public StylePropertyId propertyId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int valueCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public StylePropertyReader() { }

	public float get_dpiScaling() { }

	private int get_m_CurrentValueIndex() { }

	public StyleProperty get_property() { }

	public StylePropertyId get_propertyId() { }

	public int get_valueCount() { }

	public StylePropertyValue GetValue(int index) { }

	public StyleValueType GetValueType(int index) { }

	public bool IsKeyword(int index, StyleValueKeyword keyword) { }

	public bool IsValueType(int index, StyleValueType type) { }

	private void LoadProperties() { }

	public StylePropertyId MoveNextProperty() { }

	public static Angle ReadAngle(StylePropertyValue value) { }

	public Object ReadAsset(int index) { }

	public string ReadAsString(int index) { }

	public EntityId ReadBackground(int index) { }

	private BackgroundPosition ReadBackgroundPosition(int index, BackgroundPositionKeyword keyword) { }

	public static BackgroundPosition ReadBackgroundPosition(int valCount, StylePropertyValue val1, StylePropertyValue val2, BackgroundPositionKeyword keyword) { }

	public BackgroundPosition ReadBackgroundPositionX(int index) { }

	public BackgroundPosition ReadBackgroundPositionY(int index) { }

	public static BackgroundRepeat ReadBackgroundRepeat(int valCount, StylePropertyValue val1, StylePropertyValue val2) { }

	public BackgroundRepeat ReadBackgroundRepeat(int index) { }

	public static BackgroundSize ReadBackgroundSize(int valCount, StylePropertyValue val1, StylePropertyValue val2) { }

	public BackgroundSize ReadBackgroundSize(int index) { }

	public Color ReadColor(int index) { }

	public Cursor ReadCursor(int index) { }

	internal static Cursor ReadCursor(int valueCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3, float dpiScaling = null) { }

	public int ReadEnum(StyleEnumType enumType, int index) { }

	private static int ReadEnum(StyleEnumType enumType, StylePropertyValue value) { }

	public float ReadFloat(int index) { }

	public EntityId ReadFont(int index) { }

	public EntityId ReadFontDefinition(int index) { }

	public int ReadInt(int index) { }

	public Length ReadLength(int index) { }

	public void ReadListEasingFunction(ref UnmanagedRefCountedList<EasingFunction> result, int index) { }

	public void ReadListStylePropertyId(ref UnmanagedRefCountedList<StylePropertyId> result, int index) { }

	public void ReadListTimeValue(ref UnmanagedRefCountedList<TimeValue> result, int index) { }

	public void ReadListUnmanagedFilterFunction(ref UnmanagedRefCountedList<UnmanagedFilterFunction> result, int index) { }

	public void ReadMaterialDefinition(ref UnmanagedMaterialDefinition data, int index) { }

	public StyleRatio ReadRatio(int index) { }

	public Rotate ReadRotate(int index) { }

	public static Rotate ReadRotate(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3, StylePropertyValue val4) { }

	public static Scale ReadScale(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3) { }

	public Scale ReadScale(int index) { }

	public static TextAutoSize ReadTextAutoSize(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3) { }

	public TextAutoSize ReadTextAutoSize(int index) { }

	public static TextShadow ReadTextShadow(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3, StylePropertyValue val4) { }

	public TextShadow ReadTextShadow(int index) { }

	public TimeValue ReadTimeValue(int index) { }

	public static TransformOrigin ReadTransformOrigin(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue zVvalue) { }

	public TransformOrigin ReadTransformOrigin(int index) { }

	private static Length ReadTransformOriginEnum(StylePropertyValue value, out bool isVertical, out bool isHorizontal) { }

	public static Translate ReadTranslate(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3) { }

	public Translate ReadTranslate(int index) { }

	private void set_dpiScaling(float value) { }

	private void set_m_CurrentValueIndex(int value) { }

	private void set_property(StyleProperty value) { }

	private void set_propertyId(StylePropertyId value) { }

	private void set_valueCount(int value) { }

	public void SetContext(StyleSheet sheet, StyleComplexSelector selector, StyleVariableContext varContext, float dpiScaling = null) { }

	private void SetCurrentProperty() { }

	public void SetInlineContext(StyleSheet sheet, StyleProperty[] properties, StyleVariableContext varContext, float dpiScaling = null) { }

	internal static bool TryGetImageSourceFromValue(StylePropertyValue propertyValue, float dpiScaling, out ImageSource source) { }

	private static bool TryReadEnum(StyleEnumType enumType, StylePropertyValue value, out int intValue) { }

}

