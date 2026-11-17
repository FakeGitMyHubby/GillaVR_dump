namespace UnityEngine.UIElements;

public interface ITextEdition
{

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Func<char, bool> AcceptCharacter
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool autoCorrection
	{
		 get { } //Length: 196
		 set { } //Length: 188
	}

	internal Func<string> GetDefaultValueType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool hideMobileInput
	{
		 get { } //Length: 196
		 set { } //Length: 188
	}

	public bool hidePlaceholderOnFocus
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool hideSoftKeyboard
	{
		 get { } //Length: 196
		 set { } //Length: 188
	}

	public bool isDelayed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool isPassword
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool isReadOnly
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TouchScreenKeyboardType keyboardType
	{
		 get { } //Length: 196
		 set { } //Length: 188
	}

	public char maskChar
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int maxLength
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Action MoveFocusToCompositeRoot
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal bool multiline
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string placeholder
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TouchScreenKeyboard touchScreenKeyboard
	{
		 get { } //Length: 196
	}

	internal Action<bool> UpdateScrollOffset
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal Action UpdateTextFromValue
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal Action UpdateValueFromText
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal string CullString(string s) { }

	internal Func<char, bool> get_AcceptCharacter() { }

	public bool get_autoCorrection() { }

	internal Func<string> get_GetDefaultValueType() { }

	public bool get_hideMobileInput() { }

	public bool get_hidePlaceholderOnFocus() { }

	public bool get_hideSoftKeyboard() { }

	public bool get_isDelayed() { }

	public bool get_isPassword() { }

	public bool get_isReadOnly() { }

	public TouchScreenKeyboardType get_keyboardType() { }

	public char get_maskChar() { }

	public int get_maxLength() { }

	internal Action get_MoveFocusToCompositeRoot() { }

	internal bool get_multiline() { }

	public string get_placeholder() { }

	public TouchScreenKeyboard get_touchScreenKeyboard() { }

	internal Action<bool> get_UpdateScrollOffset() { }

	internal Action get_UpdateTextFromValue() { }

	internal Action get_UpdateValueFromText() { }

	internal void RestoreValueAndText() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SaveValueAndText() { }

	internal void set_AcceptCharacter(Func<char, bool> value) { }

	public void set_autoCorrection(bool value) { }

	internal void set_GetDefaultValueType(Func<string> value) { }

	public void set_hideMobileInput(bool value) { }

	public void set_hidePlaceholderOnFocus(bool value) { }

	public void set_hideSoftKeyboard(bool value) { }

	public void set_isDelayed(bool value) { }

	public void set_isPassword(bool value) { }

	public void set_isReadOnly(bool value) { }

	public void set_keyboardType(TouchScreenKeyboardType value) { }

	public void set_maskChar(char value) { }

	public void set_maxLength(int value) { }

	internal void set_MoveFocusToCompositeRoot(Action value) { }

	internal void set_multiline(bool value) { }

	public void set_placeholder(string value) { }

	internal void set_UpdateScrollOffset(Action<bool> value) { }

	internal void set_UpdateTextFromValue(Action value) { }

	internal void set_UpdateValueFromText(Action value) { }

	internal void UpdateText(string value) { }

}

