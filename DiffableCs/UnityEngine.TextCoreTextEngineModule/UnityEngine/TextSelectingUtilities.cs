namespace UnityEngine;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
internal class TextSelectingUtilities
{
	private enum CharacterType : int
	{
		LetterLike = null,
		Symbol = null,
		Symbol2 = null,
		WhiteSpace = null,
		NewLine = null,
	}

	public enum DblClickSnapping : byte
	{
		WORDS = null,
		PARAGRAPHS = null,
	}

	internal struct KeyEvent : IElementReaderWriter<NetworkObject>
	{
		[CompilerGenerated]
		private KeyCode <key>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private EventModifiers <modifiers>k__BackingField; //Field offset: 0x4

		public KeyCode key
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public EventModifiers modifiers
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public KeyEvent(KeyCode key, EventModifiers modifiers) { }

		[CompilerGenerated]
		[IsReadOnly]
		public override bool Equals(object obj) { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool Equals(KeyEvent other) { }

		[CompilerGenerated]
		[IsReadOnly]
		public KeyCode get_key() { }

		[CompilerGenerated]
		[IsReadOnly]
		public EventModifiers get_modifiers() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(KeyEvent left, KeyEvent right) { }

		[CompilerGenerated]
		[IsReadOnly]
		private bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[IsReadOnly]
		public override string ToString() { }

	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple<KeyEvent, TextSelectOp>> s_GlobalKeyMappings; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple<KeyEvent, TextSelectOp>> s_MacKeyMappings; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple<KeyEvent, TextSelectOp>> s_WindowsLinuxKeyMappings; //Field offset: 0x10
	public DblClickSnapping dblClickSnap; //Field offset: 0x10
	public int iAltCursorPos; //Field offset: 0x14
	public bool hasHorizontalCursorPos; //Field offset: 0x18
	private bool m_bJustSelected; //Field offset: 0x19
	private bool m_MouseDragSelectsWholeWords; //Field offset: 0x1A
	private int m_DblClickInitPosStart; //Field offset: 0x1C
	private int m_DblClickInitPosEnd; //Field offset: 0x20
	public TextHandle textHandle; //Field offset: 0x28
	private bool m_RevealCursor; //Field offset: 0x30
	private int m_CursorIndex; //Field offset: 0x34
	internal int m_SelectIndex; //Field offset: 0x38
	public Action OnCursorIndexChange; //Field offset: 0x40
	public Action OnSelectIndexChange; //Field offset: 0x48
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal Action OnRevealCursorChange; //Field offset: 0x50

	private int characterCount
	{
		 get { } //Length: 208
	}

	public int cursorIndex
	{
		 get { } //Length: 88
		 set { } //Length: 44
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal int cursorIndexNoValidation
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public bool hasSelection
	{
		 get { } //Length: 48
	}

	private int m_CharacterCount
	{
		 get { } //Length: 24
	}

	private TextElementInfo[] m_TextElementInfos
	{
		 get { } //Length: 40
	}

	public bool revealCursor
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public string selectedText
	{
		 get { } //Length: 244
	}

	public int selectIndex
	{
		 get { } //Length: 88
		 set { } //Length: 44
	}

	internal int selectIndexNoValidation
	{
		 set { } //Length: 44
	}

	private static TextSelectingUtilities() { }

	public TextSelectingUtilities(TextHandle textHandle) { }

	private int ClampTextIndex(int index) { }

	private CharacterType ClassifyChar(int index) { }

	public void ClearCursorPos() { }

	public void Copy() { }

	public void DblClickSnap(DblClickSnapping snapping) { }

	public void ExpandSelectGraphicalLineEnd() { }

	public void ExpandSelectGraphicalLineStart() { }

	private int FindEndOfClassification(int p, Direction dir) { }

	public int FindEndOfPreviousWord(int p) { }

	private int FindNextSeperator(int startPos) { }

	private int FindPrevSeperator(int startPos) { }

	public int FindStartOfNextWord(int p) { }

	private int get_characterCount() { }

	public int get_cursorIndex() { }

	internal int get_cursorIndexNoValidation() { }

	public bool get_hasSelection() { }

	private int get_m_CharacterCount() { }

	private TextElementInfo[] get_m_TextElementInfos() { }

	public bool get_revealCursor() { }

	public string get_selectedText() { }

	public int get_selectIndex() { }

	private int GetGraphicalLineEnd(int p) { }

	private int GetGraphicalLineStart(int p) { }

	public bool HandleKeyEvent(KeyCode key, EventModifiers modifiers) { }

	private int IndexOfEndOfLine(int startIndex) { }

	public void MouseDragSelectsWholeWords(bool on) { }

	protected internal void MoveCursorToPosition_Internal(Vector2 cursorPosition, bool shift) { }

	public void MoveDown() { }

	public void MoveGraphicalLineEnd() { }

	public void MoveGraphicalLineStart() { }

	public void MoveLeft() { }

	public void MoveLineEnd() { }

	public void MoveLineStart() { }

	public void MoveParagraphBackward() { }

	public void MoveParagraphForward() { }

	public void MoveRight() { }

	public void MoveTextEnd() { }

	public void MoveTextStart() { }

	public void MoveToEndOfPreviousWord() { }

	public void MoveToStartOfNextWord() { }

	public void MoveUp() { }

	public void MoveWordLeft() { }

	public void MoveWordRight() { }

	public int NextCodePointIndex(int index) { }

	public void OnFocus(bool selectAll = null) { }

	private bool PerformOperation(TextSelectOp operation) { }

	public int PreviousCodePointIndex(int index) { }

	public void SelectAll() { }

	public void SelectCurrentParagraph() { }

	public void SelectCurrentWord() { }

	public void SelectDown() { }

	public void SelectGraphicalLineEnd() { }

	public void SelectGraphicalLineStart() { }

	public void SelectLeft() { }

	public void SelectNone() { }

	public void SelectParagraphBackward() { }

	public void SelectParagraphForward() { }

	public void SelectRight() { }

	public void SelectTextEnd() { }

	public void SelectTextStart() { }

	public void SelectToEndOfPreviousWord() { }

	public void SelectToPosition(Vector2 cursorPosition) { }

	public void SelectToStartOfNextWord() { }

	public void SelectUp() { }

	public void SelectWordLeft() { }

	public void SelectWordRight() { }

	public void set_cursorIndex(int value) { }

	internal void set_cursorIndexNoValidation(int value) { }

	public void set_revealCursor(bool value) { }

	public void set_selectIndex(int value) { }

	internal void set_selectIndexNoValidation(int value) { }

	internal void SetCursorIndexWithoutNotify(int index) { }

	internal void SetSelectIndexWithoutNotify(int index) { }

	internal static Nullable<TextSelectOp> TextSelectOpFromEnum(KeyCode key, EventModifiers modifiers, bool IsMacOsFamily) { }

}

