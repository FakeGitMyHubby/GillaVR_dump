namespace UnityEngine;

[NativeConditional("ENABLE_ONSCREEN_KEYBOARD")]
[NativeHeader("Runtime/Export/TouchScreenKeyboard/TouchScreenKeyboard.bindings.h")]
[NativeHeader("Runtime/Input/KeyboardOnScreen.h")]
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

	[CompilerGenerated]
	private static bool <disableInPlaceEditing>k__BackingField; //Field offset: 0x0
	internal nint m_Ptr; //Field offset: 0x10

	public bool active
	{
		[NativeName("IsActive")]
		 get { } //Length: 76
		[NativeName("SetActive")]
		 set { } //Length: 84
	}

	public bool canGetSelection
	{
		[NativeName("CanGetSelection")]
		 get { } //Length: 76
	}

	public bool canSetSelection
	{
		[NativeName("CanSetSelection")]
		 get { } //Length: 76
	}

	public int characterLimit
	{
		[NativeName("SetCharacterLimit")]
		 set { } //Length: 84
	}

	internal static bool disableInPlaceEditing
	{
		[CompilerGenerated]
		 get { } //Length: 72
	}

	public static bool hideInput
	{
		[NativeName("SetInputHidden")]
		 set { } //Length: 60
	}

	public static InputFieldAppearance inputFieldAppearance
	{
		[NativeName("GetInputFieldAppearance")]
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
		[NativeName("GetKeyboardStatus")]
		 get { } //Length: 76
	}

	public string text
	{
		[NativeName("GetText")]
		 get { } //Length: 296
		[NativeName("SetText")]
		 set { } //Length: 456
	}

	public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	private void Destroy() { }

	protected override void Finalize() { }

	[NativeName("IsActive")]
	public bool get_active() { }

	private static bool get_active_Injected(nint _unity_self) { }

	[NativeName("CanGetSelection")]
	public bool get_canGetSelection() { }

	private static bool get_canGetSelection_Injected(nint _unity_self) { }

	[NativeName("CanSetSelection")]
	public bool get_canSetSelection() { }

	private static bool get_canSetSelection_Injected(nint _unity_self) { }

	[CompilerGenerated]
	internal static bool get_disableInPlaceEditing() { }

	[NativeName("GetInputFieldAppearance")]
	public static InputFieldAppearance get_inputFieldAppearance() { }

	public static bool get_isInPlaceEditingAllowed() { }

	public static bool get_isSupported() { }

	public RangeInt get_selection() { }

	[NativeName("GetKeyboardStatus")]
	public Status get_status() { }

	private static Status get_status_Injected(nint _unity_self) { }

	[NativeName("GetText")]
	public string get_text() { }

	private static void get_text_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	private static void GetSelection(out int start, out int length) { }

	[FreeFunction("TouchScreenKeyboard_Destroy", IsThreadSafe = True)]
	private static void Internal_Destroy(nint ptr) { }

	private static bool IsInPlaceEditingAllowed() { }

	[ExcludeFromDocs]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure) { }

	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[NativeName("SetActive")]
	public void set_active(bool value) { }

	private static void set_active_Injected(nint _unity_self, bool value) { }

	[NativeName("SetCharacterLimit")]
	public void set_characterLimit(int value) { }

	private static void set_characterLimit_Injected(nint _unity_self, int value) { }

	[NativeName("SetInputHidden")]
	public static void set_hideInput(bool value) { }

	public void set_selection(RangeInt value) { }

	[NativeName("SetText")]
	public void set_text(string value) { }

	private static void set_text_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	private static void SetSelection(int start, int length) { }

	[FreeFunction("TouchScreenKeyboard_InternalConstructorHelper")]
	private static nint TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder) { }

	private static nint TouchScreenKeyboard_InternalConstructorHelper_Injected(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, ref ManagedSpanWrapper text, ref ManagedSpanWrapper textPlaceholder) { }

}

