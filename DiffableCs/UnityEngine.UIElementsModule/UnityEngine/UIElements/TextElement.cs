namespace UnityEngine.UIElements;

public class TextElement : BindableElement, T, TElement, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ManagedJobData <.cctor>b__26_0() { }

		internal void <.cctor>b__26_1(ManagedJobData inst) { }

		internal Dictionary<EntityId, HashSet<uint>> <.cctor>b__26_2() { }

		internal void <.cctor>b__26_3(Dictionary<EntityId, HashSet<uint>> dict) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		public static Action<MeshGenerationContext> <0>__OnGenerateVisualContent; //Field offset: 0x0

	}

	[IsReadOnly]
	public struct GlyphsEnumerable
	{
		public readonly int Count; //Field offset: 0x0
		private readonly List<NativeSlice<Vertex>> m_Vertices; //Field offset: 0x8
		private readonly TextElement m_TextElement; //Field offset: 0x10

		internal GlyphsEnumerable(TextElement te, List<NativeSlice<Vertex>> vertices) { }

		internal GlyphsEnumerable(TextElement te, List<NativeSlice<Vertex>> vertices, Span<ATGMeshInfo> meshInfos) { }

		private static int ComputeCount(List<NativeSlice<Vertex>> verts) { }

	}

	internal static readonly BindingId displayTooltipWhenElidedProperty; //Field offset: 0x0
	internal static readonly BindingId emojiFallbackSupportProperty; //Field offset: 0x98
	internal static readonly BindingId enableRichTextProperty; //Field offset: 0x130
	internal static readonly BindingId isElidedProperty; //Field offset: 0x1C8
	internal static readonly BindingId parseEscapeSequencesProperty; //Field offset: 0x260
	internal static readonly BindingId textProperty; //Field offset: 0x2F8
	internal static readonly BindingId valueProperty; //Field offset: 0x390
	public static readonly string ussClassName; //Field offset: 0x428
	public static readonly string selectableUssClassName; //Field offset: 0x430
	internal static readonly string k_EllipsisText; //Field offset: 0x438
	internal static readonly BindingId autoCorrectionProperty; //Field offset: 0x440
	internal static readonly BindingId hideSoftKeyboardProperty; //Field offset: 0x4D8
	internal static readonly BindingId hideMobileInputProperty; //Field offset: 0x570
	internal static readonly BindingId keyboardTypeProperty; //Field offset: 0x608
	internal static readonly BindingId isReadOnlyProperty; //Field offset: 0x6A0
	internal static readonly BindingId isPasswordProperty; //Field offset: 0x738
	internal static readonly BindingId maxLengthProperty; //Field offset: 0x7D0
	internal static readonly BindingId maskCharProperty; //Field offset: 0x868
	internal static readonly BindingId isSelectableProperty; //Field offset: 0x900
	internal static readonly BindingId cursorIndexProperty; //Field offset: 0x998
	internal static readonly BindingId selectIndexProperty; //Field offset: 0xA30
	internal static readonly BindingId doubleClickSelectsWordProperty; //Field offset: 0xAC8
	internal static readonly BindingId tripleClickSelectsLineProperty; //Field offset: 0xB60
	internal static readonly BindingId cursorPositionProperty; //Field offset: 0xBF8
	internal static readonly BindingId selectAllOnFocusProperty; //Field offset: 0xC90
	internal static readonly BindingId selectAllOnMouseUpProperty; //Field offset: 0xD28
	internal static readonly BindingId selectionProperty; //Field offset: 0xDC0
	[CompilerGenerated]
	private Action<GlyphsEnumerable> <PostProcessTextVertices>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private UITKTextHandle <uitkTextHandle>k__BackingField; //Field offset: 0x1C8
	private string m_Text; //Field offset: 0x1D0
	private bool m_EnableRichText; //Field offset: 0x1D8
	private bool m_EmojiFallbackSupport; //Field offset: 0x1D9
	private bool m_ParseEscapeSequences; //Field offset: 0x1DA
	private bool m_DisplayTooltipWhenElided; //Field offset: 0x1DB
	[CompilerGenerated]
	private bool <isElided>k__BackingField; //Field offset: 0x1DC
	internal string elidedText; //Field offset: 0x1E0
	private bool m_WasElided; //Field offset: 0x1E8
	[CompilerGenerated]
	private FontAsset <cachedFontAsset>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private TextEditingManipulator <editingManipulator>k__BackingField; //Field offset: 0x1F8
	internal bool isInputField; //Field offset: 0x200
	private bool m_Multiline; //Field offset: 0x201
	internal TouchScreenKeyboard m_TouchScreenKeyboard; //Field offset: 0x208
	internal Action<bool> onIsReadOnlyChanged; //Field offset: 0x210
	internal TouchScreenKeyboardType m_KeyboardType; //Field offset: 0x218
	private bool m_HideSoftKeyboard; //Field offset: 0x21C
	private bool m_HideMobileInput; //Field offset: 0x21D
	private bool m_IsReadOnly; //Field offset: 0x21E
	private int m_MaxLength; //Field offset: 0x220
	private string m_PlaceholderText; //Field offset: 0x228
	[CompilerGenerated]
	private bool <UnityEngine.UIElements.ITextEdition.isDelayed>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private Func<char, bool> <UnityEngine.UIElements.ITextEdition.AcceptCharacter>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private Action<bool> <UnityEngine.UIElements.ITextEdition.UpdateScrollOffset>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private Action <UnityEngine.UIElements.ITextEdition.UpdateValueFromText>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private Action <UnityEngine.UIElements.ITextEdition.UpdateTextFromValue>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private Action <UnityEngine.UIElements.ITextEdition.MoveFocusToCompositeRoot>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private Action <OnPlaceholderChanged>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private Func<string> <UnityEngine.UIElements.ITextEdition.GetDefaultValueType>k__BackingField; //Field offset: 0x268
	private string m_RenderedText; //Field offset: 0x270
	private string m_OriginalText; //Field offset: 0x278
	private char m_MaskChar; //Field offset: 0x280
	private bool m_IsPassword; //Field offset: 0x282
	private bool m_HidePlaceholderTextOnFocus; //Field offset: 0x283
	private bool m_AutoCorrection; //Field offset: 0x284
	private TextSelectingManipulator m_SelectingManipulator; //Field offset: 0x288
	private bool m_IsSelectable; //Field offset: 0x290
	private bool m_DoubleClickSelectsWord; //Field offset: 0x291
	private bool m_TripleClickSelectsLine; //Field offset: 0x292
	private bool m_SelectAllOnFocus; //Field offset: 0x293
	private bool m_SelectAllOnMouseUp; //Field offset: 0x294
	private Color m_SelectionColor; //Field offset: 0x298
	private Color m_CursorColor; //Field offset: 0x2A8
	private float m_CursorWidth; //Field offset: 0x2B8

	[CreateProperty]
	private bool autoCorrection
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	internal FontAsset cachedFontAsset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal Color cursorColor
	{
		 get { } //Length: 20
		 set { } //Length: 104
	}

	[CreateProperty]
	private int cursorIndex
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty(ReadOnly = True)]
	private Vector2 cursorPosition
	{
		 get { } //Length: 160
	}

	[CreateProperty]
	public bool displayTooltipWhenElided
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	[CreateProperty]
	internal bool doubleClickSelectsWord
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	internal TextEditingManipulator editingManipulator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal ITextEdition edition
	{
		 get { } //Length: 4
	}

	private char effectiveMaskChar
	{
		 get { } //Length: 180
	}

	[CreateProperty]
	public bool emojiFallbackSupport
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	[CreateProperty]
	public bool enableRichText
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	internal bool hasFocus
	{
		 get { } //Length: 60
	}

	[CreateProperty]
	private bool hideMobileInput
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	private bool hideSoftKeyboard
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty(ReadOnly = True)]
	public bool isElided
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[CreateProperty]
	private bool isPassword
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	private bool isReadOnly
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	internal bool isSelectable
	{
		 get { } //Length: 156
		 set { } //Length: 168
	}

	[CreateProperty]
	private TouchScreenKeyboardType keyboardType
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	private char maskChar
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	private int maxLength
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	internal bool needsPlaceholderIfTextIsEmpty
	{
		 get { } //Length: 208
	}

	internal Action OnPlaceholderChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	[CreateProperty]
	public bool parseEscapeSequences
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public Action<GlyphsEnumerable> PostProcessTextVertices
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal RenderedText renderedText
	{
		 get { } //Length: 384
	}

	internal string renderedTextString
	{
		 get { } //Length: 172
	}

	[CreateProperty]
	private bool selectAllOnFocus
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	private bool selectAllOnMouseUp
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	[CreateProperty]
	private int selectIndex
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	internal TextSelectingManipulator selectingManipulator
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 112
	}

	[CreateProperty(ReadOnly = True)]
	public ITextSelection selection
	{
		 get { } //Length: 4
	}

	internal Color selectionColor
	{
		 get { } //Length: 20
		 set { } //Length: 104
	}

	internal bool showPlaceholderText
	{
		 get { } //Length: 60
	}

	[CreateProperty]
	public virtual string text
	{
		 get { } //Length: 148
		 set { } //Length: 168
	}

	[CreateProperty]
	internal bool tripleClickSelectsLine
	{
		 get { } //Length: 160
		 set { } //Length: 168
	}

	internal UITKTextHandle uitkTextHandle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private string UnityEngine.UIElements.INotifyValueChanged<System.String>.value
	{
		 get { } //Length: 36
		 set { } //Length: 824
	}

	private Func<char, bool> UnityEngine.UIElements.ITextEdition.AcceptCharacter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private bool UnityEngine.UIElements.ITextEdition.autoCorrection
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private Func<string> UnityEngine.UIElements.ITextEdition.GetDefaultValueType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private bool UnityEngine.UIElements.ITextEdition.hideMobileInput
	{
		 get { } //Length: 68
		 set { } //Length: 148
	}

	private bool UnityEngine.UIElements.ITextEdition.hidePlaceholderOnFocus
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool UnityEngine.UIElements.ITextEdition.hideSoftKeyboard
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private bool UnityEngine.UIElements.ITextEdition.isDelayed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private bool UnityEngine.UIElements.ITextEdition.isPassword
	{
		 get { } //Length: 8
		 set { } //Length: 148
	}

	private bool UnityEngine.UIElements.ITextEdition.isReadOnly
	{
		 get { } //Length: 44
		 set { } //Length: 276
	}

	private TouchScreenKeyboardType UnityEngine.UIElements.ITextEdition.keyboardType
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private char UnityEngine.UIElements.ITextEdition.maskChar
	{
		 get { } //Length: 8
		 set { } //Length: 264
	}

	private int UnityEngine.UIElements.ITextEdition.maxLength
	{
		 get { } //Length: 8
		 set { } //Length: 296
	}

	private Action UnityEngine.UIElements.ITextEdition.MoveFocusToCompositeRoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private bool UnityEngine.UIElements.ITextEdition.multiline
	{
		 get { } //Length: 8
		 set { } //Length: 204
	}

	private string UnityEngine.UIElements.ITextEdition.placeholder
	{
		 get { } //Length: 8
		 set { } //Length: 400
	}

	private TouchScreenKeyboard UnityEngine.UIElements.ITextEdition.touchScreenKeyboard
	{
		 get { } //Length: 8
	}

	private Action<bool> UnityEngine.UIElements.ITextEdition.UpdateScrollOffset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private Action UnityEngine.UIElements.ITextEdition.UpdateTextFromValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private Action UnityEngine.UIElements.ITextEdition.UpdateValueFromText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private int UnityEngine.UIElements.ITextSelection.cursorIndex
	{
		 get { } //Length: 204
		 set { } //Length: 476
	}

	private Vector2 UnityEngine.UIElements.ITextSelection.cursorPosition
	{
		 get { } //Length: 300
	}

	private float UnityEngine.UIElements.ITextSelection.cursorWidth
	{
		 get { } //Length: 8
	}

	private bool UnityEngine.UIElements.ITextSelection.doubleClickSelectsWord
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private bool UnityEngine.UIElements.ITextSelection.isSelectable
	{
		 get { } //Length: 32
		 set { } //Length: 200
	}

	private float UnityEngine.UIElements.ITextSelection.lineHeightAtCursorPosition
	{
		 get { } //Length: 200
	}

	private bool UnityEngine.UIElements.ITextSelection.selectAllOnFocus
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private bool UnityEngine.UIElements.ITextSelection.selectAllOnMouseUp
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	private int UnityEngine.UIElements.ITextSelection.selectIndex
	{
		 get { } //Length: 204
		 set { } //Length: 476
	}

	private bool UnityEngine.UIElements.ITextSelection.tripleClickSelectsLine
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	[CreateProperty]
	private string value
	{
		 get { } //Length: 148
		 set { } //Length: 168
	}

	private static TextElement() { }

	public TextElement() { }

	internal static bool AnySizeAutoOrNone(ref ComputedStyle computedStyle) { }

	private void BuildContextualMenu(ContextualMenuPopulateEvent evt) { }

	private void Copy(DropdownMenuAction a) { }

	private Status CopyActionStatus(DropdownMenuAction a) { }

	private void Cut(DropdownMenuAction a) { }

	private Status CutActionStatus(DropdownMenuAction a) { }

	protected internal override Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	internal void DrawCaret(MeshGenerationContext mgc) { }

	private void DrawHighlighting(MeshGenerationContext mgc) { }

	private void DrawNativeHighlighting(MeshGenerationContext mgc) { }

	private void EditionHandleEvent(EventBase evt) { }

	internal string ElideText(string drawText, string ellipsisText, float width, TextOverflowPosition textOverflowPosition) { }

	private bool get_autoCorrection() { }

	[CompilerGenerated]
	internal FontAsset get_cachedFontAsset() { }

	internal Color get_cursorColor() { }

	private int get_cursorIndex() { }

	private Vector2 get_cursorPosition() { }

	public bool get_displayTooltipWhenElided() { }

	internal bool get_doubleClickSelectsWord() { }

	[CompilerGenerated]
	internal TextEditingManipulator get_editingManipulator() { }

	internal ITextEdition get_edition() { }

	private char get_effectiveMaskChar() { }

	public bool get_emojiFallbackSupport() { }

	public bool get_enableRichText() { }

	internal bool get_hasFocus() { }

	private bool get_hideMobileInput() { }

	private bool get_hideSoftKeyboard() { }

	[CompilerGenerated]
	public bool get_isElided() { }

	private bool get_isPassword() { }

	private bool get_isReadOnly() { }

	internal bool get_isSelectable() { }

	private TouchScreenKeyboardType get_keyboardType() { }

	private char get_maskChar() { }

	private int get_maxLength() { }

	internal bool get_needsPlaceholderIfTextIsEmpty() { }

	[CompilerGenerated]
	internal Action get_OnPlaceholderChanged() { }

	public bool get_parseEscapeSequences() { }

	[CompilerGenerated]
	public Action<GlyphsEnumerable> get_PostProcessTextVertices() { }

	internal RenderedText get_renderedText() { }

	internal string get_renderedTextString() { }

	private bool get_selectAllOnFocus() { }

	private bool get_selectAllOnMouseUp() { }

	private int get_selectIndex() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TextSelectingManipulator get_selectingManipulator() { }

	public ITextSelection get_selection() { }

	internal Color get_selectionColor() { }

	internal bool get_showPlaceholderText() { }

	public virtual string get_text() { }

	internal bool get_tripleClickSelectsLine() { }

	[CompilerGenerated]
	internal UITKTextHandle get_uitkTextHandle() { }

	private string get_value() { }

	private string GetDefaultValueType() { }

	private int GetLastCharacterAt(int lineIndex) { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(ContextualMenuPopulateEvent), typeof(KeyDownEvent), typeof(KeyUpEvent), typeof(ValidateCommandEvent), typeof(ExecuteCommandEvent), typeof(FocusEvent), typeof(BlurEvent), typeof(FocusInEvent), typeof(FocusOutEvent), typeof(PointerDownEvent), typeof(PointerUpEvent), typeof(PointerMoveEvent), typeof(NavigationMoveEvent), typeof(NavigationSubmitEvent), typeof(NavigationCancelEvent), typeof(IMEEvent), typeof(GeometryChangedEvent), typeof(AttachToPanelEvent), typeof(DetachFromPanelEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	public void MarkDirtyText() { }

	public Vector2 MeasureTextSize(string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode) { }

	private void OnAttachToPanel(AttachToPanelEvent attachEvent) { }

	private void OnDetachFromPanel(DetachFromPanelEvent detachEvent) { }

	internal void OnGenerateTextOver(MeshGenerationContext mgc) { }

	internal void OnGenerateTextOverNative(MeshGenerationContext mgc) { }

	internal static void OnGenerateVisualContent(MeshGenerationContext mgc) { }

	private void Paste(DropdownMenuAction a) { }

	private Status PasteActionStatus(DropdownMenuAction a) { }

	private void ProcessMenuCommand(string command) { }

	internal void RefreshCachedFontAsset() { }

	private void set_autoCorrection(bool value) { }

	[CompilerGenerated]
	private void set_cachedFontAsset(FontAsset value) { }

	internal void set_cursorColor(Color value) { }

	private void set_cursorIndex(int value) { }

	public void set_displayTooltipWhenElided(bool value) { }

	internal void set_doubleClickSelectsWord(bool value) { }

	[CompilerGenerated]
	private void set_editingManipulator(TextEditingManipulator value) { }

	public void set_emojiFallbackSupport(bool value) { }

	public void set_enableRichText(bool value) { }

	private void set_hideMobileInput(bool value) { }

	private void set_hideSoftKeyboard(bool value) { }

	[CompilerGenerated]
	private void set_isElided(bool value) { }

	private void set_isPassword(bool value) { }

	private void set_isReadOnly(bool value) { }

	internal void set_isSelectable(bool value) { }

	private void set_keyboardType(TouchScreenKeyboardType value) { }

	private void set_maskChar(char value) { }

	private void set_maxLength(int value) { }

	[CompilerGenerated]
	internal void set_OnPlaceholderChanged(Action value) { }

	public void set_parseEscapeSequences(bool value) { }

	private void set_selectAllOnFocus(bool value) { }

	private void set_selectAllOnMouseUp(bool value) { }

	private void set_selectIndex(int value) { }

	internal void set_selectionColor(Color value) { }

	public virtual void set_text(string value) { }

	internal void set_tripleClickSelectsLine(bool value) { }

	[CompilerGenerated]
	internal void set_uitkTextHandle(UITKTextHandle value) { }

	private void set_value(string value) { }

	private void SetRenderedText(string value) { }

	private bool ShouldElide() { }

	private string UnityEngine.UIElements.INotifyValueChanged<System.String>.get_value() { }

	private void UnityEngine.UIElements.INotifyValueChanged<System.String>.set_value(string value) { }

	private void UnityEngine.UIElements.INotifyValueChanged<System.String>.SetValueWithoutNotify(string newValue) { }

	private string UnityEngine.UIElements.ITextEdition.CullString(string s) { }

	[CompilerGenerated]
	private Func<char, bool> UnityEngine.UIElements.ITextEdition.get_AcceptCharacter() { }

	private bool UnityEngine.UIElements.ITextEdition.get_autoCorrection() { }

	[CompilerGenerated]
	private Func<string> UnityEngine.UIElements.ITextEdition.get_GetDefaultValueType() { }

	private bool UnityEngine.UIElements.ITextEdition.get_hideMobileInput() { }

	private bool UnityEngine.UIElements.ITextEdition.get_hidePlaceholderOnFocus() { }

	private bool UnityEngine.UIElements.ITextEdition.get_hideSoftKeyboard() { }

	[CompilerGenerated]
	private bool UnityEngine.UIElements.ITextEdition.get_isDelayed() { }

	private bool UnityEngine.UIElements.ITextEdition.get_isPassword() { }

	private bool UnityEngine.UIElements.ITextEdition.get_isReadOnly() { }

	private TouchScreenKeyboardType UnityEngine.UIElements.ITextEdition.get_keyboardType() { }

	private char UnityEngine.UIElements.ITextEdition.get_maskChar() { }

	private int UnityEngine.UIElements.ITextEdition.get_maxLength() { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.ITextEdition.get_MoveFocusToCompositeRoot() { }

	private bool UnityEngine.UIElements.ITextEdition.get_multiline() { }

	private string UnityEngine.UIElements.ITextEdition.get_placeholder() { }

	private TouchScreenKeyboard UnityEngine.UIElements.ITextEdition.get_touchScreenKeyboard() { }

	[CompilerGenerated]
	private Action<bool> UnityEngine.UIElements.ITextEdition.get_UpdateScrollOffset() { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.ITextEdition.get_UpdateTextFromValue() { }

	[CompilerGenerated]
	private Action UnityEngine.UIElements.ITextEdition.get_UpdateValueFromText() { }

	private void UnityEngine.UIElements.ITextEdition.RestoreValueAndText() { }

	private void UnityEngine.UIElements.ITextEdition.SaveValueAndText() { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_AcceptCharacter(Func<char, bool> value) { }

	private void UnityEngine.UIElements.ITextEdition.set_autoCorrection(bool value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_GetDefaultValueType(Func<string> value) { }

	private void UnityEngine.UIElements.ITextEdition.set_hideMobileInput(bool value) { }

	private void UnityEngine.UIElements.ITextEdition.set_hidePlaceholderOnFocus(bool value) { }

	private void UnityEngine.UIElements.ITextEdition.set_hideSoftKeyboard(bool value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_isDelayed(bool value) { }

	private void UnityEngine.UIElements.ITextEdition.set_isPassword(bool value) { }

	private void UnityEngine.UIElements.ITextEdition.set_isReadOnly(bool value) { }

	private void UnityEngine.UIElements.ITextEdition.set_keyboardType(TouchScreenKeyboardType value) { }

	private void UnityEngine.UIElements.ITextEdition.set_maskChar(char value) { }

	private void UnityEngine.UIElements.ITextEdition.set_maxLength(int value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_MoveFocusToCompositeRoot(Action value) { }

	private void UnityEngine.UIElements.ITextEdition.set_multiline(bool value) { }

	private void UnityEngine.UIElements.ITextEdition.set_placeholder(string value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_UpdateScrollOffset(Action<bool> value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_UpdateTextFromValue(Action value) { }

	[CompilerGenerated]
	private void UnityEngine.UIElements.ITextEdition.set_UpdateValueFromText(Action value) { }

	private void UnityEngine.UIElements.ITextEdition.UpdateText(string value) { }

	private int UnityEngine.UIElements.ITextSelection.get_cursorIndex() { }

	private Vector2 UnityEngine.UIElements.ITextSelection.get_cursorPosition() { }

	private float UnityEngine.UIElements.ITextSelection.get_cursorWidth() { }

	private bool UnityEngine.UIElements.ITextSelection.get_doubleClickSelectsWord() { }

	private bool UnityEngine.UIElements.ITextSelection.get_isSelectable() { }

	private float UnityEngine.UIElements.ITextSelection.get_lineHeightAtCursorPosition() { }

	private bool UnityEngine.UIElements.ITextSelection.get_selectAllOnFocus() { }

	private bool UnityEngine.UIElements.ITextSelection.get_selectAllOnMouseUp() { }

	private int UnityEngine.UIElements.ITextSelection.get_selectIndex() { }

	private bool UnityEngine.UIElements.ITextSelection.get_tripleClickSelectsLine() { }

	private bool UnityEngine.UIElements.ITextSelection.HasSelection() { }

	private void UnityEngine.UIElements.ITextSelection.SelectNone() { }

	private void UnityEngine.UIElements.ITextSelection.set_cursorIndex(int value) { }

	private void UnityEngine.UIElements.ITextSelection.set_doubleClickSelectsWord(bool value) { }

	private void UnityEngine.UIElements.ITextSelection.set_isSelectable(bool value) { }

	private void UnityEngine.UIElements.ITextSelection.set_selectAllOnFocus(bool value) { }

	private void UnityEngine.UIElements.ITextSelection.set_selectAllOnMouseUp(bool value) { }

	private void UnityEngine.UIElements.ITextSelection.set_selectIndex(int value) { }

	private void UnityEngine.UIElements.ITextSelection.set_tripleClickSelectsLine(bool value) { }

	private void UpdateTooltip() { }

	private void UpdateVisibleText() { }

}

