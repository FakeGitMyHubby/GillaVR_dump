namespace UnityEngine;

public class TouchScreenKeyboard
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(ComputeBuffer computeBuffer) { }

	}

	public enum InputFieldAppearance : int
	{
		Customizable = null,
		AlwaysVisible = null,
		AlwaysHidden = null,
	}

	public enum Status : int
	{
		Visible = null,
		Done = null,
		Canceled = null,
		LostFocus = null,
	}

	private static bool <disableInPlaceEditing>k__BackingField; //Field offset: 0x0
	internal nint m_Ptr; //Field offset: 0x10

	public bool active
	{
		 get { } //Length: 76
		 set { } //Length: 84
	}

	public bool canGetSelection
	{
		 get { } //Length: 76
	}

	public bool canSetSelection
	{
		 get { } //Length: 76
	}

	public int characterLimit
	{
		 set { } //Length: 84
	}

	internal static bool disableInPlaceEditing
	{
		 get { } //Length: 72
	}

	public static bool hideInput
	{
		 set { } //Length: 60
	}

	public static InputFieldAppearance inputFieldAppearance
	{
		 get { } //Length: 40
	}

	public static bool isInPlaceEditingAllowed
	{
		 get { } //Length: 108
	}

	public static bool isSupported
	{
		 get { } //Length: 200
	}

	public RangeInt selection
	{
		 get { } //Length: 76
		 set { } //Length: 264
	}

	public Status status
	{
		 get { } //Length: 76
	}

	public string text
	{
		 get { } //Length: 296
		 set { } //Length: 456
	}

	public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	private void Destroy() { }

	protected override void Finalize() { }

	public bool get_active() { }

	private static bool get_active_Injected(nint _unity_self) { }

	public bool get_canGetSelection() { }

	private static bool get_canGetSelection_Injected(nint _unity_self) { }

	public bool get_canSetSelection() { }

	private static bool get_canSetSelection_Injected(nint _unity_self) { }

	internal static bool get_disableInPlaceEditing() { }

	public static InputFieldAppearance get_inputFieldAppearance() { }

	public static bool get_isInPlaceEditingAllowed() { }

	public static bool get_isSupported() { }

	public RangeInt get_selection() { }

	public Status get_status() { }

	private static Status get_status_Injected(nint _unity_self) { }

	public string get_text() { }

	private static void get_text_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	private static void GetSelection(out int start, out int length) { }

	private static void Internal_Destroy(nint ptr) { }

	private static bool IsInPlaceEditingAllowed() { }

	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure) { }

	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	public void set_active(bool value) { }

	private static void set_active_Injected(nint _unity_self, bool value) { }

	public void set_characterLimit(int value) { }

	private static void set_characterLimit_Injected(nint _unity_self, int value) { }

	public static void set_hideInput(bool value) { }

	public void set_selection(RangeInt value) { }

	public void set_text(string value) { }

	private static void set_text_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	private static void SetSelection(int start, int length) { }

	private static nint TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder) { }

	private static nint TouchScreenKeyboard_InternalConstructorHelper_Injected(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, ref ManagedSpanWrapper text, ref ManagedSpanWrapper textPlaceholder) { }

}

