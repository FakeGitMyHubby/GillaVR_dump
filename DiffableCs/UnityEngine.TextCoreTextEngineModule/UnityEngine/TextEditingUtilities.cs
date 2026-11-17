namespace UnityEngine;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
internal class TextEditingUtilities
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple<KeyEvent, TextEditOp>> s_GlobalKeyMappings; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple<KeyEvent, TextEditOp>> s_MacKeyMappings; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple<KeyEvent, TextEditOp>> s_WindowsLinuxKeyMappings; //Field offset: 0x10
	private TextSelectingUtilities m_TextSelectingUtility; //Field offset: 0x10
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal TextHandle textHandle; //Field offset: 0x18
	private int m_CursorIndexSavedState; //Field offset: 0x20
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool isCompositionActive; //Field offset: 0x24
	private bool m_UpdateImeWindowPosition; //Field offset: 0x25
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal Action OnTextChanged; //Field offset: 0x28
	public bool multiline; //Field offset: 0x30
	private string m_Text; //Field offset: 0x38
	private char m_HighSurrogate; //Field offset: 0x40

	private int cursorIndex
	{
		 get { } //Length: 20
		 set { } //Length: 60
	}

	private int cursorIndexNoValidation
	{
		 get { } //Length: 24
		 set { } //Length: 60
	}

	private bool hasSelection
	{
		 get { } //Length: 60
	}

	internal bool revealCursor
	{
		 set { } //Length: 64
	}

	private int selectIndex
	{
		 get { } //Length: 20
		 set { } //Length: 60
	}

	private int selectIndexNoValidation
	{
		 set { } //Length: 60
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal int stringCursorIndex
	{
		 get { } //Length: 52
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal int stringSelectIndex
	{
		 get { } //Length: 52
	}

	public string text
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	private static TextEditingUtilities() { }

	public TextEditingUtilities(TextSelectingUtilities selectingUtilities, TextHandle textHandle, string text) { }

	public bool Backspace() { }

	public bool CanPaste() { }

	public bool Cut() { }

	public bool Delete() { }

	public bool DeleteLineBack() { }

	public bool DeleteSelection() { }

	public bool DeleteWordBack() { }

	public bool DeleteWordForward() { }

	public void EnableCursorPreviewState() { }

	public string GeneratePreviewString(bool richText) { }

	private int get_cursorIndex() { }

	private int get_cursorIndexNoValidation() { }

	private bool get_hasSelection() { }

	private int get_selectIndex() { }

	internal int get_stringCursorIndex() { }

	internal int get_stringSelectIndex() { }

	public string get_text() { }

	public bool HandleKeyEvent(KeyCode key, EventModifiers modifiers) { }

	public bool Insert(char c) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void OnBlur() { }

	public bool Paste() { }

	private void PerformOperation(TextEditOp operation) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool PhysicalKeyboardCanBeUsed() { }

	private static string ReplaceNewlinesWithSpaces(string value) { }

	public void ReplaceSelection(string replace) { }

	public void RestoreCursorState() { }

	private void set_cursorIndex(int value) { }

	private void set_cursorIndexNoValidation(int value) { }

	internal void set_revealCursor(bool value) { }

	private void set_selectIndex(int value) { }

	private void set_selectIndexNoValidation(int value) { }

	public void set_text(string value) { }

	public void SetImeWindowPosition(Vector2 worldPosition) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal void SetTextWithoutNotify(string value) { }

	public bool ShouldUpdateImeWindowPosition() { }

	internal static Nullable<TextEditOp> TextEditOpFromEnum(KeyCode key, EventModifiers modifiers, bool IsMacOsFamily) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool TouchScreenKeyboardCanBeUsed() { }

	public bool UpdateImeState() { }

}

