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
	private TextInputBase<TEvent> m_TextInputBase; //Field offset: 0x0
	internal bool m_UpdateTextFromValue; //Field offset: 0x0

	public bool autoCorrection
	{
		 get { } //Length: 172
		 set { } //Length: 388
	}

	private protected override bool canSwitchToMixedValue
	{
		 get { } //Length: 48
	}

	public int cursorIndex
	{
		 get { } //Length: 172
		 set { } //Length: 384
	}

	public Vector2 cursorPosition
	{
		 get { } //Length: 172
	}

	public bool doubleClickSelectsWord
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public bool emojiFallbackSupport
	{
		 get { } //Length: 36
		 set { } //Length: 188
	}

	public bool hideMobileInput
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	internal bool hidePlaceholderOnFocus
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public bool hideSoftKeyboard
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public bool isDelayed
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public bool isPasswordField
	{
		 get { } //Length: 172
		 set { } //Length: 408
	}

	public bool isReadOnly
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public TouchScreenKeyboardType keyboardType
	{
		 get { } //Length: 172
		 set { } //Length: 384
	}

	public char maskChar
	{
		 get { } //Length: 172
		 set { } //Length: 388
	}

	public int maxLength
	{
		 get { } //Length: 172
		 set { } //Length: 544
	}

	internal string placeholderText
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public bool selectAllOnFocus
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public bool selectAllOnMouseUp
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public int selectIndex
	{
		 get { } //Length: 172
		 set { } //Length: 384
	}

	public string text
	{
		 get { } //Length: 32
		protected internal set { } //Length: 32
	}

	public ITextEdition textEdition
	{
		 get { } //Length: 36
	}

	protected internal TextInputBase<TEvent> textInputBase
	{
		 get { } //Length: 8
	}

	public ITextSelection textSelection
	{
		 get { } //Length: 36
	}

	public bool tripleClickSelectsLine
	{
		 get { } //Length: 172
		 set { } //Length: 392
	}

	public ScrollerVisibility verticalScrollerVisibility
	{
		 get { } //Length: 24
		 set { } //Length: 132
	}

	private static TextInputBaseField`1() { }

	protected TextInputBaseField`1(string label, int maxLength, char maskChar, TextInputBase<TEvent> textInputBase) { }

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

	protected internal TextInputBase<TEvent> get_textInputBase() { }

	public ITextSelection get_textSelection() { }

	public bool get_tripleClickSelectsLine() { }

	public ScrollerVisibility get_verticalScrollerVisibility() { }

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

	internal void set_placeholderText(string value) { }

	public void set_selectAllOnFocus(bool value) { }

	public void set_selectAllOnMouseUp(bool value) { }

	public void set_selectIndex(int value) { }

	protected internal void set_text(string value) { }

	public void set_tripleClickSelectsLine(bool value) { }

	public void set_verticalScrollerVisibility(ScrollerVisibility value) { }

	public override void SetValueWithoutNotify(TEvent newValue) { }

	protected abstract TEvent StringToValue(string str) { }

	protected override void UpdateMixedValueContent() { }

	internal void UpdatePlaceholderClassList(ChangeEvent<TEvent> evt = null) { }

	internal virtual void UpdateTextFromValue() { }

	internal virtual void UpdateValueFromText() { }

	protected abstract string ValueToString(TEvent value) { }

}

