namespace UnityEngine.UIElements;

public abstract class TextInputBaseField`1 : T
{
	private class TextInput
	{

		public bool multiline
		{
			 get { } //Length: 192
			 set { } //Length: 692
		}

		private TextField parentTextField
		{
			 get { } //Length: 120
		}

		public TextInput() { }

		public bool get_multiline() { }

		private TextField get_parentTextField() { }

		public void set_multiline(bool value) { }

	}

	internal static readonly BindingId autoCorrectionProperty; //Field offset: 0x0
	public static readonly string textInputUssName; //Field offset: 0x0
	internal static readonly string multilineInputWithScrollViewUssClassName; //Field offset: 0x0
	public static readonly string placeholderUssClassName; //Field offset: 0x0
	public static readonly string multilineInputUssClassName; //Field offset: 0x0
	public static readonly string singleLineInputUssClassName; //Field offset: 0x0
	internal static readonly string multilineContainerClassName; //Field offset: 0x0
	public static readonly string inputUssClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x0
	private static CustomStyleProperty<Color> s_CursorColorProperty; //Field offset: 0x0
	private static CustomStyleProperty<Color> s_SelectionColorProperty; //Field offset: 0x0
	internal static readonly BindingId verticalScrollerVisibilityProperty; //Field offset: 0x0
	internal static readonly BindingId maskCharProperty; //Field offset: 0x0
	internal static readonly BindingId isDelayedProperty; //Field offset: 0x0
	internal static readonly BindingId emojiFallbackSupportProperty; //Field offset: 0x0
	internal static readonly BindingId tripleClickSelectsLineProperty; //Field offset: 0x0
	internal static readonly BindingId textEditionProperty; //Field offset: 0x0
	internal static readonly BindingId maxLengthProperty; //Field offset: 0x0
	internal static readonly BindingId selectAllOnMouseUpProperty; //Field offset: 0x0
	internal static readonly BindingId selectAllOnFocusProperty; //Field offset: 0x0
	internal static readonly BindingId selectIndexProperty; //Field offset: 0x0
	internal static readonly BindingId cursorPositionProperty; //Field offset: 0x0
	internal static readonly BindingId cursorIndexProperty; //Field offset: 0x0
	internal static readonly BindingId placeholderTextProperty; //Field offset: 0x0
	internal static readonly BindingId doubleClickSelectsWordProperty; //Field offset: 0x0
	internal static readonly BindingId textSelectionProperty; //Field offset: 0x0
	internal static readonly BindingId isPasswordFieldProperty; //Field offset: 0x0
	internal static readonly BindingId isReadOnlyProperty; //Field offset: 0x0
	internal static readonly BindingId keyboardTypeProperty; //Field offset: 0x0
	internal static readonly BindingId hidePlaceholderOnFocusProperty; //Field offset: 0x0
	internal static readonly BindingId hideSoftKeyboardProperty; //Field offset: 0x0
	internal static readonly BindingId hideMobileInputProperty; //Field offset: 0x0
	private TextInputBase<TValueType> m_TextInputBase; //Field offset: 0x0
	internal bool m_UpdateTextFromValue; //Field offset: 0x0

	[CreateProperty]
	public bool autoCorrection
	{
		 get { } //Length: 172
		 set { } //Length: 388
	}

	private protected override bool canSwitchToMixedValue
	{
		 get { } //Length: 48
	}

	[CreateProperty]
	public int cursorIndex
	{
		 get { } //Length: 172
		 set { } //Length: 384
	}

	[CreateProperty(ReadOnly = True)]
	public Vector2 cursorPosition
	{
		 get { } //Length: 172
	}

	[CreateProperty]
	public bool doubleClickSelectsWord
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public bool emojiFallbackSupport
	{
		 get { } //Length: 36
		 set { } //Length: 188
	}

	[CreateProperty]
	public bool hideMobileInput
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	internal bool hidePlaceholderOnFocus
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public bool hideSoftKeyboard
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public bool isDelayed
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public bool isPasswordField
	{
		 get { } //Length: 172
		 set { } //Length: 408
	}

	[CreateProperty]
	public bool isReadOnly
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public TouchScreenKeyboardType keyboardType
	{
		 get { } //Length: 172
		 set { } //Length: 384
	}

	[CreateProperty]
	public char maskChar
	{
		 get { } //Length: 172
		 set { } //Length: 388
	}

	[CreateProperty]
	public int maxLength
	{
		 get { } //Length: 172
		 set { } //Length: 544
	}

	[CreateProperty]
	internal string placeholderText
	{
		 get { } //Length: 172
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 set { } //Length: 392
	}

	[CreateProperty]
	public bool selectAllOnFocus
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public bool selectAllOnMouseUp
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public int selectIndex
	{
		 get { } //Length: 172
		 set { } //Length: 384
	}

	public string text
	{
		 get { } //Length: 44
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		protected internal set { } //Length: 20
	}

	[CreateProperty(ReadOnly = True)]
	public ITextEdition textEdition
	{
		 get { } //Length: 36
	}

	protected internal TextInputBase<TValueType> textInputBase
	{
		 get { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	public ITextSelection textSelection
	{
		 get { } //Length: 36
	}

	[CreateProperty]
	public bool tripleClickSelectsLine
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	[CreateProperty]
	public ScrollerVisibility verticalScrollerVisibility
	{
		 get { } //Length: 24
		 set { } //Length: 132
	}

	private static TextInputBaseField`1() { }

	protected TextInputBaseField`1(string label, int maxLength, char maskChar, TextInputBase<TValueType> textInputBase) { }

	public bool get_autoCorrection() { }

	private protected override bool get_canSwitchToMixedValue() { }

	public int get_cursorIndex() { }

	public Vector2 get_cursorPosition() { }

	public bool get_doubleClickSelectsWord() { }

	public bool get_emojiFallbackSupport() { }

	public bool get_hideMobileInput() { }

	internal bool get_hidePlaceholderOnFocus() { }

	public bool get_hideSoftKeyboard() { }

	public bool get_isDelayed() { }

	public bool get_isPasswordField() { }

	public bool get_isReadOnly() { }

	public TouchScreenKeyboardType get_keyboardType() { }

	public char get_maskChar() { }

	public int get_maxLength() { }

	internal string get_placeholderText() { }

	public bool get_selectAllOnFocus() { }

	public bool get_selectAllOnMouseUp() { }

	public int get_selectIndex() { }

	public string get_text() { }

	public ITextEdition get_textEdition() { }

	protected internal TextInputBase<TValueType> get_textInputBase() { }

	public ITextSelection get_textSelection() { }

	public bool get_tripleClickSelectsLine() { }

	public ScrollerVisibility get_verticalScrollerVisibility() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(NavigationSubmitEvent), typeof(FocusInEvent), typeof(FocusEvent), typeof(FocusOutEvent), typeof(BlurEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	private void OnFieldCustomStyleResolved(CustomStyleResolvedEvent e) { }

	internal void OnPlaceholderChanged() { }

	public void set_autoCorrection(bool value) { }

	public void set_cursorIndex(int value) { }

	public void set_doubleClickSelectsWord(bool value) { }

	public void set_emojiFallbackSupport(bool value) { }

	public void set_hideMobileInput(bool value) { }

	internal void set_hidePlaceholderOnFocus(bool value) { }

	public void set_hideSoftKeyboard(bool value) { }

	public void set_isDelayed(bool value) { }

	public void set_isPasswordField(bool value) { }

	public void set_isReadOnly(bool value) { }

	public void set_keyboardType(TouchScreenKeyboardType value) { }

	public void set_maskChar(char value) { }

	public void set_maxLength(int value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_placeholderText(string value) { }

	public void set_selectAllOnFocus(bool value) { }

	public void set_selectAllOnMouseUp(bool value) { }

	public void set_selectIndex(int value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	protected internal void set_text(string value) { }

	public void set_tripleClickSelectsLine(bool value) { }

	public void set_verticalScrollerVisibility(ScrollerVisibility value) { }

	public override void SetValueWithoutNotify(TValueType newValue) { }

	protected abstract TValueType StringToValue(string str) { }

	protected override void UpdateMixedValueContent() { }

	internal void UpdatePlaceholderClassList(ChangeEvent<TValueType> evt = null) { }

	internal virtual void UpdateTextFromValue() { }

	internal virtual void UpdateValueFromText() { }

	protected abstract string ValueToString(TValueType value) { }

}

