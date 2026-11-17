namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Legacy/Input Field", 103)]
[UGUIHelpURL("InputField")]
public class InputField : Selectable, T, IEnumerable<T>, T, IEnumerable<TKey>, T, IEnumerable<TProfileId>, T, IEnumerable<TValue>, T
{
	[CompilerGenerated]
	private sealed class <CaretBlink>d__172 : T, IEnumerable<T>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public InputField <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <CaretBlink>d__172(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum CharacterValidation : int
	{
		None = null,
		Integer = null,
		Decimal = null,
		Alphanumeric = null,
		Name = null,
		EmailAddress = null,
	}

	public enum ContentType : int
	{
		Standard = null,
		Autocorrected = null,
		IntegerNumber = null,
		DecimalNumber = null,
		Alphanumeric = null,
		Name = null,
		EmailAddress = null,
		Password = null,
		Pin = null,
		Custom = null,
	}

	protected enum EditState : int
	{
		Continue = null,
		Finish = null,
	}

	public class EndEditEvent
	{

		public EndEditEvent() { }

	}

	public enum InputType : int
	{
		Standard = null,
		AutoCorrect = null,
		Password = null,
	}

	public enum LineType : int
	{
		SingleLine = null,
		MultiLineSubmit = null,
		MultiLineNewline = null,
	}

	public class OnChangeEvent
	{

		public OnChangeEvent() { }

	}

	public delegate OnValidateInput
	{

		public OnValidateInput(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string text, int charIndex, char addedChar, AsyncCallback callback, object object) { }

		public virtual char EndInvoke(IAsyncResult result) { }

		public virtual char Invoke(string text, int charIndex, char addedChar) { }

	}

	public enum Origin360 : int
	{
		Bottom = null,
		Right = null,
		Top = null,
		Left = null,
	}

	public class SubmitEvent
	{

		public SubmitEvent() { }

	}

	private const int k_MaxTextLength = null; //Field offset: 0x0
	private static readonly char[] kSeparators; //Field offset: 0x0
	private const string kOculusQuestDeviceModel = null; //Field offset: 0x0
	private const string kEmailSpecialCharacters = null; //Field offset: 0x0
	private const float kVScrollSpeed = null; //Field offset: 0x0
	private const float kHScrollSpeed = null; //Field offset: 0x0
	private static bool s_IsQuestDeviceEvaluated; //Field offset: 0x8
	private static bool s_IsQuestDevice; //Field offset: 0x9
	protected TouchScreenKeyboard m_Keyboard; //Field offset: 0x100
	[FormerlySerializedAs("text")]
	[SerializeField]
	protected Text m_TextComponent; //Field offset: 0x108
	[SerializeField]
	protected Graphic m_Placeholder; //Field offset: 0x110
	[SerializeField]
	private ContentType m_ContentType; //Field offset: 0x118
	[FormerlySerializedAs("inputType")]
	[SerializeField]
	private InputType m_InputType; //Field offset: 0x11C
	[FormerlySerializedAs("asteriskChar")]
	[SerializeField]
	private char m_AsteriskChar; //Field offset: 0x120
	[FormerlySerializedAs("keyboardType")]
	[SerializeField]
	private TouchScreenKeyboardType m_KeyboardType; //Field offset: 0x124
	[SerializeField]
	private LineType m_LineType; //Field offset: 0x128
	[FormerlySerializedAs("hideMobileInput")]
	[SerializeField]
	private bool m_HideMobileInput; //Field offset: 0x12C
	[FormerlySerializedAs("validation")]
	[SerializeField]
	private CharacterValidation m_CharacterValidation; //Field offset: 0x130
	[FormerlySerializedAs("characterLimit")]
	[SerializeField]
	private int m_CharacterLimit; //Field offset: 0x134
	[FormerlySerializedAs("onSubmit")]
	[FormerlySerializedAs("m_OnSubmit")]
	[FormerlySerializedAs("m_EndEdit")]
	[FormerlySerializedAs("m_OnEndEdit")]
	[SerializeField]
	private SubmitEvent m_OnSubmit; //Field offset: 0x138
	[SerializeField]
	private EndEditEvent m_OnDidEndEdit; //Field offset: 0x140
	[FormerlySerializedAs("onValueChange")]
	[FormerlySerializedAs("m_OnValueChange")]
	[SerializeField]
	private OnChangeEvent m_OnValueChanged; //Field offset: 0x148
	[FormerlySerializedAs("onValidateInput")]
	[SerializeField]
	private OnValidateInput m_OnValidateInput; //Field offset: 0x150
	[FormerlySerializedAs("selectionColor")]
	[SerializeField]
	private Color m_CaretColor; //Field offset: 0x158
	[SerializeField]
	private bool m_CustomCaretColor; //Field offset: 0x168
	[SerializeField]
	private Color m_SelectionColor; //Field offset: 0x16C
	[FormerlySerializedAs("mValue")]
	[Multiline]
	[SerializeField]
	protected string m_Text; //Field offset: 0x180
	[Range(0, 4)]
	[SerializeField]
	private float m_CaretBlinkRate; //Field offset: 0x188
	[Range(1, 5)]
	[SerializeField]
	private int m_CaretWidth; //Field offset: 0x18C
	[SerializeField]
	private bool m_ReadOnly; //Field offset: 0x190
	[SerializeField]
	private bool m_ShouldActivateOnSelect; //Field offset: 0x191
	protected int m_CaretPosition; //Field offset: 0x194
	protected int m_CaretSelectPosition; //Field offset: 0x198
	private RectTransform caretRectTrans; //Field offset: 0x1A0
	protected UIVertex[] m_CursorVerts; //Field offset: 0x1A8
	private TextGenerator m_InputTextCache; //Field offset: 0x1B0
	private CanvasRenderer m_CachedInputRenderer; //Field offset: 0x1B8
	private bool m_PreventFontCallback; //Field offset: 0x1C0
	protected Mesh m_Mesh; //Field offset: 0x1C8
	private bool m_AllowInput; //Field offset: 0x1D0
	private bool m_ShouldActivateNextUpdate; //Field offset: 0x1D1
	private bool m_UpdateDrag; //Field offset: 0x1D2
	private bool m_DragPositionOutOfBounds; //Field offset: 0x1D3
	protected bool m_CaretVisible; //Field offset: 0x1D4
	private Coroutine m_BlinkCoroutine; //Field offset: 0x1D8
	private float m_BlinkStartTime; //Field offset: 0x1E0
	protected int m_DrawStart; //Field offset: 0x1E4
	protected int m_DrawEnd; //Field offset: 0x1E8
	private Coroutine m_DragCoroutine; //Field offset: 0x1F0
	private string m_OriginalText; //Field offset: 0x1F8
	private bool m_WasCanceled; //Field offset: 0x200
	private bool m_HasDoneFocusTransition; //Field offset: 0x201
	private WaitForSecondsRealtime m_WaitForSecondsRealtime; //Field offset: 0x208
	private bool m_TouchKeyboardAllowsInPlaceEditing; //Field offset: 0x210
	private bool m_IsCompositionActive; //Field offset: 0x211
	private Event m_ProcessingEvent; //Field offset: 0x218

	public char asteriskChar
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	protected TextGenerator cachedInputTextGenerator
	{
		 get { } //Length: 112
	}

	public float caretBlinkRate
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public Color caretColor
	{
		 get { } //Length: 68
		 set { } //Length: 44
	}

	public int caretPosition
	{
		 get { } //Length: 36
		 set { } //Length: 40
	}

	protected int caretPositionInternal
	{
		 get { } //Length: 36
		 set { } //Length: 52
	}

	protected int caretSelectPositionInternal
	{
		 get { } //Length: 36
		 set { } //Length: 52
	}

	public int caretWidth
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int characterLimit
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public CharacterValidation characterValidation
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private static string clipboard
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private string compositionString
	{
		 get { } //Length: 148
	}

	public ContentType contentType
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public bool customCaretColor
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public virtual float flexibleHeight
	{
		 get { } //Length: 8
	}

	public virtual float flexibleWidth
	{
		 get { } //Length: 8
	}

	private bool hasSelection
	{
		 get { } //Length: 48
	}

	private BaseInput input
	{
		 get { } //Length: 272
	}

	public InputType inputType
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public bool isFocused
	{
		 get { } //Length: 8
	}

	public TouchScreenKeyboardType keyboardType
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public virtual int layoutPriority
	{
		 get { } //Length: 8
	}

	public LineType lineType
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	protected Mesh mesh
	{
		 get { } //Length: 164
	}

	public virtual float minHeight
	{
		 get { } //Length: 8
	}

	public virtual float minWidth
	{
		 get { } //Length: 8
	}

	public bool multiLine
	{
		 get { } //Length: 20
	}

	public EndEditEvent onEndEdit
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public SubmitEvent onSubmit
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public OnValidateInput onValidateInput
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	[Obsolete("onValueChange has been renamed to onValueChanged")]
	public OnChangeEvent onValueChange
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public OnChangeEvent onValueChanged
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public Graphic placeholder
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 352
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 332
	}

	public bool readOnly
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int selectionAnchorPosition
	{
		 get { } //Length: 36
		 set { } //Length: 88
	}

	public Color selectionColor
	{
		 get { } //Length: 20
		 set { } //Length: 44
	}

	public int selectionFocusPosition
	{
		 get { } //Length: 36
		 set { } //Length: 88
	}

	public virtual bool shouldActivateOnSelect
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	public bool shouldHideMobileInput
	{
		 get { } //Length: 136
		 set { } //Length: 88
	}

	public string text
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Text textComponent
	{
		 get { } //Length: 8
		 set { } //Length: 640
	}

	public TouchScreenKeyboard touchScreenKeyboard
	{
		 get { } //Length: 8
	}

	public bool wasCanceled
	{
		 get { } //Length: 8
	}

	private static InputField() { }

	protected InputField() { }

	public void ActivateInputField() { }

	private void ActivateInputFieldInternal() { }

	protected virtual void Append(string input) { }

	protected virtual void Append(char input) { }

	private void AssignPositioningIfNeeded() { }

	protected override void Awake() { }

	private void Backspace() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	[IteratorStateMachine(typeof(<CaretBlink>d__172))]
	private IEnumerator CaretBlink() { }

	protected void ClampPos(ref int pos) { }

	private void CreateCursorVerts() { }

	public void DeactivateInputField() { }

	private void Delete() { }

	private int DetermineCharacterLine(int charPos, TextGenerator generator) { }

	protected override void DoStateTransition(SelectionState state, bool instant) { }

	private void EnforceContentType() { }

	private void EnforceTextHOverflow() { }

	private int FindtNextWordBegin() { }

	private int FindtPrevWordBegin() { }

	public void ForceLabelUpdate() { }

	private void ForwardSpace() { }

	private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset) { }

	private void GenerateHighlight(VertexHelper vbo, Vector2 roundingOffset) { }

	public char get_asteriskChar() { }

	protected TextGenerator get_cachedInputTextGenerator() { }

	public float get_caretBlinkRate() { }

	public Color get_caretColor() { }

	public int get_caretPosition() { }

	protected int get_caretPositionInternal() { }

	protected int get_caretSelectPositionInternal() { }

	public int get_caretWidth() { }

	public int get_characterLimit() { }

	public CharacterValidation get_characterValidation() { }

	private static string get_clipboard() { }

	private string get_compositionString() { }

	public ContentType get_contentType() { }

	public bool get_customCaretColor() { }

	public virtual float get_flexibleHeight() { }

	public virtual float get_flexibleWidth() { }

	private bool get_hasSelection() { }

	private BaseInput get_input() { }

	public InputType get_inputType() { }

	public bool get_isFocused() { }

	public TouchScreenKeyboardType get_keyboardType() { }

	public virtual int get_layoutPriority() { }

	public LineType get_lineType() { }

	protected Mesh get_mesh() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	public bool get_multiLine() { }

	public EndEditEvent get_onEndEdit() { }

	public SubmitEvent get_onSubmit() { }

	public OnValidateInput get_onValidateInput() { }

	public OnChangeEvent get_onValueChange() { }

	public OnChangeEvent get_onValueChanged() { }

	public Graphic get_placeholder() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	public bool get_readOnly() { }

	public int get_selectionAnchorPosition() { }

	public Color get_selectionColor() { }

	public int get_selectionFocusPosition() { }

	public virtual bool get_shouldActivateOnSelect() { }

	public bool get_shouldHideMobileInput() { }

	public string get_text() { }

	public Text get_textComponent() { }

	public TouchScreenKeyboard get_touchScreenKeyboard() { }

	public bool get_wasCanceled() { }

	protected int GetCharacterIndexFromPosition(Vector2 pos) { }

	private RangeInt GetInternalSelection() { }

	private static int GetLineEndPosition(TextGenerator gen, int line) { }

	private static int GetLineStartPosition(TextGenerator gen, int line) { }

	private string GetSelectedString() { }

	private int GetUnclampedCharacterLineFromPosition(Vector2 pos, TextGenerator generator) { }

	public virtual void GraphicUpdateComplete() { }

	private bool InPlaceEditing() { }

	private bool InPlaceEditingChanged() { }

	private void Insert(char c) { }

	private bool IsSelectionVisible() { }

	private bool IsValidChar(char c) { }

	protected EditState KeyPressed(Event evt) { }

	protected virtual void LateUpdate() { }

	public virtual void LayoutComplete() { }

	private int LineDownCharacterPosition(int originalPos, bool goToLastChar) { }

	private int LineUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	private void MarkGeometryAsDirty() { }

	private bool MayDrag(PointerEventData eventData) { }

	[IteratorStateMachine(typeof(<MouseDragOutsideRect>d__196))]
	private IEnumerator MouseDragOutsideRect(PointerEventData eventData) { }

	private void MoveDown(bool shift) { }

	private void MoveDown(bool shift, bool goToLastChar) { }

	private void MoveLeft(bool shift, bool ctrl) { }

	private void MoveRight(bool shift, bool ctrl) { }

	public void MoveTextEnd(bool shift) { }

	public void MoveTextStart(bool shift) { }

	private void MoveUp(bool shift) { }

	private void MoveUp(bool shift, bool goToFirstChar) { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDeselect(BaseEventData eventData) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	public virtual void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	private void OnFillVBO(Mesh vbo) { }

	protected void OnFocus() { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnSelect(BaseEventData eventData) { }

	public virtual void OnSubmit(BaseEventData eventData) { }

	public virtual void OnUpdateSelected(BaseEventData eventData) { }

	public void ProcessEvent(Event e) { }

	public virtual void Rebuild(CanvasUpdate update) { }

	[Obsolete("This function is no longer used. Please use RectTransformUtility.ScreenPointToLocalPointInRectangle() instead.")]
	public Vector2 ScreenToLocal(Vector2 screen) { }

	protected void SelectAll() { }

	protected void SendOnEndEdit() { }

	protected void SendOnSubmit() { }

	private void SendOnValueChanged() { }

	private void SendOnValueChangedAndUpdateLabel() { }

	public void set_asteriskChar(char value) { }

	public void set_caretBlinkRate(float value) { }

	public void set_caretColor(Color value) { }

	public void set_caretPosition(int value) { }

	protected void set_caretPositionInternal(int value) { }

	protected void set_caretSelectPositionInternal(int value) { }

	public void set_caretWidth(int value) { }

	public void set_characterLimit(int value) { }

	public void set_characterValidation(CharacterValidation value) { }

	private static void set_clipboard(string value) { }

	public void set_contentType(ContentType value) { }

	public void set_customCaretColor(bool value) { }

	public void set_inputType(InputType value) { }

	public void set_keyboardType(TouchScreenKeyboardType value) { }

	public void set_lineType(LineType value) { }

	public void set_onEndEdit(EndEditEvent value) { }

	public void set_onSubmit(SubmitEvent value) { }

	public void set_onValidateInput(OnValidateInput value) { }

	public void set_onValueChange(OnChangeEvent value) { }

	public void set_onValueChanged(OnChangeEvent value) { }

	public void set_placeholder(Graphic value) { }

	public void set_readOnly(bool value) { }

	public void set_selectionAnchorPosition(int value) { }

	public void set_selectionColor(Color value) { }

	public void set_selectionFocusPosition(int value) { }

	public virtual void set_shouldActivateOnSelect(bool value) { }

	public void set_shouldHideMobileInput(bool value) { }

	public void set_text(string value) { }

	public void set_textComponent(Text value) { }

	private void SetCaretActive() { }

	private void SetCaretVisible() { }

	private void SetDrawRangeToContainCaretPosition(int caretPos) { }

	private void SetText(string value, bool sendCallback = null) { }

	public void SetTextWithoutNotify(string input) { }

	private void SetToCustom() { }

	private void SetToCustomIfContentTypeIsNot(ContentType[] allowedContentTypes) { }

	private bool TouchScreenKeyboardShouldBeUsed() { }

	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	private void UpdateCaretFromKeyboard() { }

	private void UpdateCaretMaterial() { }

	private void UpdateGeometry() { }

	private void UpdateKeyboardCaret() { }

	protected void UpdateLabel() { }

	private void UpdateTouchKeyboardFromEditChanges() { }

	protected char Validate(string text, int pos, char ch) { }

}

