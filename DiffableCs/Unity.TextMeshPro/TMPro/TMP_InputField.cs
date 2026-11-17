namespace TMPro;

[AddComponentMenu("UI (Canvas)/TextMeshPro - Input Field", 11)]
[TMPHelpURL("index")]
public class TMP_InputField : Selectable, T, Func<T, T, int>, T, Func<T, T, int>, T, Func<T, T, int>, T, Func<T, T, bool>, T, Func<T, T, bool>, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GlyphPairAdjustmentRecord, uint> <>9__25_0; //Field offset: 0x8
		public static Func<GlyphPairAdjustmentRecord, uint> <>9__25_1; //Field offset: 0x10
		public static Func<MarkToBaseAdjustmentRecord, uint> <>9__26_0; //Field offset: 0x18
		public static Func<MarkToBaseAdjustmentRecord, uint> <>9__26_1; //Field offset: 0x20
		public static Func<MarkToMarkAdjustmentRecord, uint> <>9__27_0; //Field offset: 0x28
		public static Func<MarkToMarkAdjustmentRecord, uint> <>9__27_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal uint <SortGlyphPairAdjustmentRecords>b__25_0(GlyphPairAdjustmentRecord s) { }

		internal uint <SortGlyphPairAdjustmentRecords>b__25_1(GlyphPairAdjustmentRecord s) { }

		internal uint <SortMarkToBaseAdjustmentRecords>b__26_0(MarkToBaseAdjustmentRecord s) { }

		internal uint <SortMarkToBaseAdjustmentRecords>b__26_1(MarkToBaseAdjustmentRecord s) { }

		internal uint <SortMarkToMarkAdjustmentRecords>b__27_0(MarkToMarkAdjustmentRecord s) { }

		internal uint <SortMarkToMarkAdjustmentRecords>b__27_1(MarkToMarkAdjustmentRecord s) { }

	}

	[CompilerGenerated]
	private sealed class <CaretBlink>d__295 : T, Func<Vector2, Vector3>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TMP_InputField <>4__this; //Field offset: 0x20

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
		public <CaretBlink>d__295(int <>1__state) { }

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
		Digit = null,
		Integer = null,
		Decimal = null,
		Alphanumeric = null,
		Name = null,
		Regex = null,
		EmailAddress = null,
		CustomValidator = null,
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

	public class SelectionEvent
	{

		public SelectionEvent() { }

	}

	public class SubmitEvent
	{

		public SubmitEvent() { }

	}

	public class TextSelectionEvent
	{

		public TextSelectionEvent() { }

	}

	public class TouchScreenKeyboardEvent
	{

		public TouchScreenKeyboardEvent() { }

	}

	private const float kHScrollSpeed = null; //Field offset: 0x0
	private static readonly char[] kSeparators; //Field offset: 0x0
	private const string kEmailSpecialCharacters = null; //Field offset: 0x0
	private const string kOculusQuestDeviceModel = null; //Field offset: 0x0
	private const float kVScrollSpeed = null; //Field offset: 0x0
	private static bool s_IsQuestDeviceEvaluated; //Field offset: 0x8
	private static bool s_IsQuestDevice; //Field offset: 0x9
	protected TouchScreenKeyboard m_SoftKeyboard; //Field offset: 0x100
	protected RectTransform m_RectTransform; //Field offset: 0x108
	[SerializeField]
	protected RectTransform m_TextViewport; //Field offset: 0x110
	protected RectMask2D m_TextComponentRectMask; //Field offset: 0x118
	protected RectMask2D m_TextViewportRectMask; //Field offset: 0x120
	[SerializeField]
	protected TMP_Text m_TextComponent; //Field offset: 0x128
	protected RectTransform m_TextComponentRectTransform; //Field offset: 0x130
	[SerializeField]
	protected Graphic m_Placeholder; //Field offset: 0x138
	[SerializeField]
	protected Scrollbar m_VerticalScrollbar; //Field offset: 0x140
	[SerializeField]
	protected TMP_ScrollbarEventHandler m_VerticalScrollbarEventHandler; //Field offset: 0x148
	private bool m_IsDrivenByLayoutComponents; //Field offset: 0x150
	[SerializeField]
	private LayoutGroup m_LayoutGroup; //Field offset: 0x158
	private IScrollHandler m_IScrollHandlerParent; //Field offset: 0x160
	private float m_ScrollPosition; //Field offset: 0x168
	[SerializeField]
	protected float m_ScrollSensitivity; //Field offset: 0x16C
	[SerializeField]
	private ContentType m_ContentType; //Field offset: 0x170
	[SerializeField]
	private InputType m_InputType; //Field offset: 0x174
	[SerializeField]
	private char m_AsteriskChar; //Field offset: 0x178
	[SerializeField]
	private TouchScreenKeyboardType m_KeyboardType; //Field offset: 0x17C
	[SerializeField]
	private LineType m_LineType; //Field offset: 0x180
	[SerializeField]
	private bool m_HideMobileInput; //Field offset: 0x184
	[SerializeField]
	private bool m_HideSoftKeyboard; //Field offset: 0x185
	[SerializeField]
	private CharacterValidation m_CharacterValidation; //Field offset: 0x188
	[SerializeField]
	private string m_RegexValue; //Field offset: 0x190
	[SerializeField]
	private float m_GlobalPointSize; //Field offset: 0x198
	[SerializeField]
	private int m_CharacterLimit; //Field offset: 0x19C
	[SerializeField]
	private SubmitEvent m_OnEndEdit; //Field offset: 0x1A0
	[SerializeField]
	private SubmitEvent m_OnSubmit; //Field offset: 0x1A8
	[SerializeField]
	private SelectionEvent m_OnSelect; //Field offset: 0x1B0
	[SerializeField]
	private SelectionEvent m_OnDeselect; //Field offset: 0x1B8
	[SerializeField]
	private TextSelectionEvent m_OnTextSelection; //Field offset: 0x1C0
	[SerializeField]
	private TextSelectionEvent m_OnEndTextSelection; //Field offset: 0x1C8
	[SerializeField]
	private OnChangeEvent m_OnValueChanged; //Field offset: 0x1D0
	[SerializeField]
	private TouchScreenKeyboardEvent m_OnTouchScreenKeyboardStatusChanged; //Field offset: 0x1D8
	[SerializeField]
	private OnValidateInput m_OnValidateInput; //Field offset: 0x1E0
	[SerializeField]
	private Color m_CaretColor; //Field offset: 0x1E8
	[SerializeField]
	private bool m_CustomCaretColor; //Field offset: 0x1F8
	[SerializeField]
	private Color m_SelectionColor; //Field offset: 0x1FC
	[SerializeField]
	[TextArea(5, 10)]
	protected string m_Text; //Field offset: 0x210
	[Range(0, 4)]
	[SerializeField]
	private float m_CaretBlinkRate; //Field offset: 0x218
	[Range(1, 5)]
	[SerializeField]
	private int m_CaretWidth; //Field offset: 0x21C
	[SerializeField]
	private bool m_ReadOnly; //Field offset: 0x220
	[SerializeField]
	private bool m_RichText; //Field offset: 0x221
	protected int m_StringPosition; //Field offset: 0x224
	protected int m_StringSelectPosition; //Field offset: 0x228
	protected int m_CaretPosition; //Field offset: 0x22C
	protected int m_CaretSelectPosition; //Field offset: 0x230
	private RectTransform caretRectTrans; //Field offset: 0x238
	protected UIVertex[] m_CursorVerts; //Field offset: 0x240
	private CanvasRenderer m_CachedInputRenderer; //Field offset: 0x248
	private Vector2 m_LastPosition; //Field offset: 0x250
	protected Mesh m_Mesh; //Field offset: 0x258
	private bool m_AllowInput; //Field offset: 0x260
	private bool m_ShouldActivateNextUpdate; //Field offset: 0x261
	private bool m_UpdateDrag; //Field offset: 0x262
	private bool m_DragPositionOutOfBounds; //Field offset: 0x263
	protected bool m_CaretVisible; //Field offset: 0x264
	private Coroutine m_BlinkCoroutine; //Field offset: 0x268
	private float m_BlinkStartTime; //Field offset: 0x270
	private Coroutine m_DragCoroutine; //Field offset: 0x278
	private string m_OriginalText; //Field offset: 0x280
	private bool m_WasCanceled; //Field offset: 0x288
	private bool m_HasDoneFocusTransition; //Field offset: 0x289
	private WaitForSecondsRealtime m_WaitForSecondsRealtime; //Field offset: 0x290
	private bool m_PreventCallback; //Field offset: 0x298
	private bool m_TouchKeyboardAllowsInPlaceEditing; //Field offset: 0x299
	private bool m_IsTextComponentUpdateRequired; //Field offset: 0x29A
	private bool m_HasTextBeenRemoved; //Field offset: 0x29B
	private float m_PointerDownClickStartTime; //Field offset: 0x29C
	private float m_KeyDownStartTime; //Field offset: 0x2A0
	private float m_DoubleClickDelay; //Field offset: 0x2A4
	private bool m_IsApplePlatform; //Field offset: 0x2A8
	private bool m_IsCompositionActive; //Field offset: 0x2A9
	private bool m_ShouldUpdateIMEWindowPosition; //Field offset: 0x2AA
	private int m_PreviousIMEInsertionLine; //Field offset: 0x2AC
	[SerializeField]
	protected TMP_FontAsset m_GlobalFontAsset; //Field offset: 0x2B0
	[SerializeField]
	protected bool m_OnFocusSelectAll; //Field offset: 0x2B8
	protected bool m_isSelectAll; //Field offset: 0x2B9
	[SerializeField]
	protected bool m_ResetOnDeActivation; //Field offset: 0x2BA
	private bool m_SelectionStillActive; //Field offset: 0x2BB
	private bool m_ReleaseSelection; //Field offset: 0x2BC
	private KeyCode m_LastKeyCode; //Field offset: 0x2C0
	private GameObject m_PreviouslySelectedObject; //Field offset: 0x2C8
	[SerializeField]
	private bool m_KeepTextSelectionVisible; //Field offset: 0x2D0
	[SerializeField]
	private bool m_RestoreOriginalTextOnEscape; //Field offset: 0x2D1
	[SerializeField]
	protected bool m_isRichTextEditingAllowed; //Field offset: 0x2D2
	[SerializeField]
	protected int m_LineLimit; //Field offset: 0x2D4
	public bool isAlert; //Field offset: 0x2D8
	[SerializeField]
	protected TMP_InputValidator m_InputValidator; //Field offset: 0x2E0
	[SerializeField]
	private bool m_ShouldActivateOnSelect; //Field offset: 0x2E8
	private bool m_isSelected; //Field offset: 0x2E9
	private bool m_IsStringPositionDirty; //Field offset: 0x2EA
	private bool m_IsCaretPositionDirty; //Field offset: 0x2EB
	private bool m_forceRectTransformAdjustment; //Field offset: 0x2EC
	private bool m_IsKeyboardBeingClosedInTouchscreen; //Field offset: 0x2ED
	private Event m_ProcessingEvent; //Field offset: 0x2F0

	public char asteriskChar
	{
		 get { } //Length: 8
		 set { } //Length: 116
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
		 get { } //Length: 24
		 set { } //Length: 48
	}

	protected int caretPositionInternal
	{
		 get { } //Length: 24
		 set { } //Length: 16
	}

	protected int caretSelectPositionInternal
	{
		 get { } //Length: 24
		 set { } //Length: 16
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

	private int compositionLength
	{
		 get { } //Length: 44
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

	public TMP_FontAsset fontAsset
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	private bool hasSelection
	{
		 get { } //Length: 60
	}

	private BaseInput inputSystem
	{
		 get { } //Length: 272
	}

	public InputType inputType
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public TMP_InputValidator inputValidator
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public bool isFocused
	{
		 get { } //Length: 8
	}

	public bool isRichTextEditingAllowed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool keepTextSelectionVisible
	{
		 get { } //Length: 8
		 set { } //Length: 8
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

	public int lineLimit
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public LineType lineType
	{
		 get { } //Length: 8
		 set { } //Length: 192
	}

	protected Mesh mesh
	{
		 get { } //Length: 168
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

	public SelectionEvent onDeselect
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public SubmitEvent onEndEdit
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public TextSelectionEvent onEndTextSelection
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public bool onFocusSelectAll
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SelectionEvent onSelect
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public SubmitEvent onSubmit
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public TextSelectionEvent onTextSelection
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public TouchScreenKeyboardEvent onTouchScreenKeyboardStatusChanged
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public OnValidateInput onValidateInput
	{
		 get { } //Length: 8
		 set { } //Length: 88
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

	public float pointSize
	{
		 get { } //Length: 8
		 set { } //Length: 176
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 304
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 304
	}

	public bool readOnly
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool resetOnDeActivation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool restoreOriginalTextOnEscape
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool richText
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float scrollSensitivity
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public int selectionAnchorPosition
	{
		 get { } //Length: 24
		 set { } //Length: 60
	}

	public Color selectionColor
	{
		 get { } //Length: 20
		 set { } //Length: 44
	}

	public int selectionFocusPosition
	{
		 get { } //Length: 24
		 set { } //Length: 60
	}

	public int selectionStringAnchorPosition
	{
		 get { } //Length: 24
		 set { } //Length: 92
	}

	public int selectionStringFocusPosition
	{
		 get { } //Length: 24
		 set { } //Length: 92
	}

	public virtual bool shouldActivateOnSelect
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	public bool shouldHideMobileInput
	{
		 get { } //Length: 152
		 set { } //Length: 200
	}

	public bool shouldHideSoftKeyboard
	{
		 get { } //Length: 224
		 set { } //Length: 356
	}

	public int stringPosition
	{
		 get { } //Length: 24
		 set { } //Length: 48
	}

	protected int stringPositionInternal
	{
		 get { } //Length: 24
		 set { } //Length: 56
	}

	protected int stringSelectPositionInternal
	{
		 get { } //Length: 24
		 set { } //Length: 56
	}

	public string text
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TMP_Text textComponent
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public RectTransform textViewport
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public TouchScreenKeyboard touchScreenKeyboard
	{
		 get { } //Length: 8
	}

	public Scrollbar verticalScrollbar
	{
		 get { } //Length: 8
		 set { } //Length: 420
	}

	public bool wasCanceled
	{
		 get { } //Length: 8
	}

	private static TMP_InputField() { }

	protected TMP_InputField() { }

	public void ActivateInputField() { }

	private void ActivateInputFieldInternal() { }

	private void AdjustRectTransformRelativeToViewport(Vector2 startPosition, float height, bool isCharVisible) { }

	private void AdjustTextPositionRelativeToViewport(float relativePosition) { }

	protected virtual void Append(char input) { }

	protected virtual void Append(string input) { }

	private void AssignPositioningIfNeeded() { }

	protected override void Awake() { }

	private void Backspace() { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	[IteratorStateMachine(typeof(<CaretBlink>d__295))]
	private IEnumerator CaretBlink() { }

	private int ClampArrayIndex(int index) { }

	protected void ClampCaretPos(ref int pos) { }

	protected void ClampStringPos(ref int pos) { }

	private void CreateCursorVerts() { }

	public void DeactivateInputField(bool clearSelection = null) { }

	private void Delete() { }

	private void DeleteKey() { }

	protected override void DoStateTransition(SelectionState state, bool instant) { }

	private void EnforceContentType() { }

	private int FindNextWordBegin() { }

	private int FindPrevWordBegin() { }

	public void ForceLabelUpdate() { }

	private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset) { }

	private void GenerateHighlight(VertexHelper vbo, Vector2 roundingOffset) { }

	public char get_asteriskChar() { }

	public float get_caretBlinkRate() { }

	public Color get_caretColor() { }

	public int get_caretPosition() { }

	protected int get_caretPositionInternal() { }

	protected int get_caretSelectPositionInternal() { }

	public int get_caretWidth() { }

	public int get_characterLimit() { }

	public CharacterValidation get_characterValidation() { }

	private static string get_clipboard() { }

	private int get_compositionLength() { }

	private string get_compositionString() { }

	public ContentType get_contentType() { }

	public bool get_customCaretColor() { }

	public virtual float get_flexibleHeight() { }

	public virtual float get_flexibleWidth() { }

	public TMP_FontAsset get_fontAsset() { }

	private bool get_hasSelection() { }

	private BaseInput get_inputSystem() { }

	public InputType get_inputType() { }

	public TMP_InputValidator get_inputValidator() { }

	public bool get_isFocused() { }

	public bool get_isRichTextEditingAllowed() { }

	public bool get_keepTextSelectionVisible() { }

	public TouchScreenKeyboardType get_keyboardType() { }

	public virtual int get_layoutPriority() { }

	public int get_lineLimit() { }

	public LineType get_lineType() { }

	protected Mesh get_mesh() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	public bool get_multiLine() { }

	public SelectionEvent get_onDeselect() { }

	public SubmitEvent get_onEndEdit() { }

	public TextSelectionEvent get_onEndTextSelection() { }

	public bool get_onFocusSelectAll() { }

	public SelectionEvent get_onSelect() { }

	public SubmitEvent get_onSubmit() { }

	public TextSelectionEvent get_onTextSelection() { }

	public TouchScreenKeyboardEvent get_onTouchScreenKeyboardStatusChanged() { }

	public OnValidateInput get_onValidateInput() { }

	public OnChangeEvent get_onValueChanged() { }

	public Graphic get_placeholder() { }

	public float get_pointSize() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	public bool get_readOnly() { }

	public bool get_resetOnDeActivation() { }

	public bool get_restoreOriginalTextOnEscape() { }

	public bool get_richText() { }

	public float get_scrollSensitivity() { }

	public int get_selectionAnchorPosition() { }

	public Color get_selectionColor() { }

	public int get_selectionFocusPosition() { }

	public int get_selectionStringAnchorPosition() { }

	public int get_selectionStringFocusPosition() { }

	public virtual bool get_shouldActivateOnSelect() { }

	public bool get_shouldHideMobileInput() { }

	public bool get_shouldHideSoftKeyboard() { }

	public int get_stringPosition() { }

	protected int get_stringPositionInternal() { }

	protected int get_stringSelectPositionInternal() { }

	public string get_text() { }

	public TMP_Text get_textComponent() { }

	public RectTransform get_textViewport() { }

	public TouchScreenKeyboard get_touchScreenKeyboard() { }

	public Scrollbar get_verticalScrollbar() { }

	public bool get_wasCanceled() { }

	private int GetCaretPositionFromStringIndex(int stringIndex) { }

	private int GetMaxCaretPositionFromStringIndex(int stringIndex) { }

	private int GetMinCaretPositionFromStringIndex(int stringIndex) { }

	private float GetScrollPositionRelativeToViewport() { }

	private string GetSelectedString() { }

	private int GetStringIndexFromCaretPosition(int caretPosition) { }

	public virtual void GraphicUpdateComplete() { }

	private bool InPlaceEditing() { }

	private bool InPlaceEditingChanged() { }

	private void Insert(char c) { }

	private bool isKeyboardUsingEvents() { }

	private bool isUWP() { }

	protected virtual bool IsValidChar(char c) { }

	protected EditState KeyPressed(Event evt) { }

	protected virtual void LateUpdate() { }

	public virtual void LayoutComplete() { }

	private int LineDownCharacterPosition(int originalPos, bool goToLastChar) { }

	private int LineUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	private void MarkGeometryAsDirty() { }

	private bool MayDrag(PointerEventData eventData) { }

	[IteratorStateMachine(typeof(<MouseDragOutsideRect>d__316))]
	private IEnumerator MouseDragOutsideRect(PointerEventData eventData) { }

	private void MoveDown(bool shift) { }

	private void MoveDown(bool shift, bool goToLastChar) { }

	private void MoveLeft(bool shift, bool ctrl) { }

	private void MovePageDown(bool shift, bool goToLastChar) { }

	private void MovePageDown(bool shift) { }

	private void MovePageUp(bool shift, bool goToFirstChar) { }

	private void MovePageUp(bool shift) { }

	private void MoveRight(bool shift, bool ctrl) { }

	public void MoveTextEnd(bool shift) { }

	public void MoveTextStart(bool shift) { }

	public void MoveToEndOfLine(bool shift, bool ctrl) { }

	public void MoveToStartOfLine(bool shift, bool ctrl) { }

	private void MoveUp(bool shift) { }

	private void MoveUp(bool shift, bool goToFirstChar) { }

	private void ON_TEXT_CHANGED(Object obj) { }

	public virtual void OnBeginDrag(PointerEventData eventData) { }

	public virtual void OnCancel(BaseEventData eventData) { }

	public void OnControlClick() { }

	public override void OnDeselect(BaseEventData eventData) { }

	protected override void OnDisable() { }

	public virtual void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public virtual void OnEndDrag(PointerEventData eventData) { }

	private void OnFillVBO(Mesh vbo) { }

	protected void OnFocus() { }

	public override void OnMove(AxisEventData eventData) { }

	public virtual void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnScroll(PointerEventData eventData) { }

	private void OnScrollbarValueChange(float value) { }

	public override void OnSelect(BaseEventData eventData) { }

	public virtual void OnSubmit(BaseEventData eventData) { }

	public virtual void OnUpdateSelected(BaseEventData eventData) { }

	private int PageDownCharacterPosition(int originalPos, bool goToLastChar) { }

	private int PageUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	public void ProcessEvent(Event e) { }

	public virtual void Rebuild(CanvasUpdate update) { }

	public void ReleaseSelection() { }

	protected void SelectAll() { }

	protected void SendOnEndEdit() { }

	protected void SendOnEndTextSelection() { }

	protected void SendOnFocus() { }

	protected void SendOnFocusLost() { }

	protected void SendOnSubmit() { }

	protected void SendOnTextSelection() { }

	private void SendOnValueChanged() { }

	private void SendOnValueChangedAndUpdateLabel() { }

	protected void SendTouchScreenKeyboardStatusChanged() { }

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

	public void set_fontAsset(TMP_FontAsset value) { }

	public void set_inputType(InputType value) { }

	public void set_inputValidator(TMP_InputValidator value) { }

	public void set_isRichTextEditingAllowed(bool value) { }

	public void set_keepTextSelectionVisible(bool value) { }

	public void set_keyboardType(TouchScreenKeyboardType value) { }

	public void set_lineLimit(int value) { }

	public void set_lineType(LineType value) { }

	public void set_onDeselect(SelectionEvent value) { }

	public void set_onEndEdit(SubmitEvent value) { }

	public void set_onEndTextSelection(TextSelectionEvent value) { }

	public void set_onFocusSelectAll(bool value) { }

	public void set_onSelect(SelectionEvent value) { }

	public void set_onSubmit(SubmitEvent value) { }

	public void set_onTextSelection(TextSelectionEvent value) { }

	public void set_onTouchScreenKeyboardStatusChanged(TouchScreenKeyboardEvent value) { }

	public void set_onValidateInput(OnValidateInput value) { }

	public void set_onValueChanged(OnChangeEvent value) { }

	public void set_placeholder(Graphic value) { }

	public void set_pointSize(float value) { }

	public void set_readOnly(bool value) { }

	public void set_resetOnDeActivation(bool value) { }

	public void set_restoreOriginalTextOnEscape(bool value) { }

	public void set_richText(bool value) { }

	public void set_scrollSensitivity(float value) { }

	public void set_selectionAnchorPosition(int value) { }

	public void set_selectionColor(Color value) { }

	public void set_selectionFocusPosition(int value) { }

	public void set_selectionStringAnchorPosition(int value) { }

	public void set_selectionStringFocusPosition(int value) { }

	public virtual void set_shouldActivateOnSelect(bool value) { }

	public void set_shouldHideMobileInput(bool value) { }

	public void set_shouldHideSoftKeyboard(bool value) { }

	public void set_stringPosition(int value) { }

	protected void set_stringPositionInternal(int value) { }

	protected void set_stringSelectPositionInternal(int value) { }

	public void set_text(string value) { }

	public void set_textComponent(TMP_Text value) { }

	public void set_textViewport(RectTransform value) { }

	public void set_verticalScrollbar(Scrollbar value) { }

	private void SetCaretActive() { }

	private void SetCaretVisible() { }

	public void SetGlobalFontAsset(TMP_FontAsset fontAsset) { }

	public void SetGlobalPointSize(float pointSize) { }

	private void SetText(string value, bool sendCallback = null) { }

	private void SetTextComponentRichTextMode() { }

	private void SetTextComponentWrapMode() { }

	public void SetTextWithoutNotify(string input) { }

	private void SetToCustom() { }

	private void SetToCustom(CharacterValidation characterValidation) { }

	private void SetToCustomIfContentTypeIsNot(ContentType[] allowedContentTypes) { }

	private bool TouchScreenKeyboardShouldBeUsed() { }

	private Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	private void UpdateCaretPositionFromStringIndex() { }

	private void UpdateGeometry() { }

	private void UpdateKeyboardStringPosition() { }

	protected void UpdateLabel() { }

	private void UpdateMaskRegions() { }

	private void UpdateScrollbar() { }

	private void UpdateStringIndexFromCaretPosition() { }

	private void UpdateStringPositionFromKeyboard() { }

	private void UpdateTouchKeyboardFromEditChanges() { }

	protected char Validate(string text, int pos, char ch) { }

}

