namespace UnityEngine.UIElements;

public class TextField
{
	[CompilerGenerated]
	private struct <>c__DisplayClass56_0
	{
		public GenericDropdownMenu <>4__this; //Field offset: 0x0
		public int selectedIndex; //Field offset: 0x8

	}

	internal static readonly BindingId multilineProperty; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x98
	public static readonly string labelUssClassName; //Field offset: 0xA0
	public static readonly string inputUssClassName; //Field offset: 0xA8

	[CreateProperty]
	public bool multiline
	{
		 get { } //Length: 24
		 set { } //Length: 172
	}

	private TextInput textInput
	{
		 get { } //Length: 132
	}

	public override string value
	{
		 get { } //Length: 60
		 set { } //Length: 264
	}

	private static TextField() { }

	public TextField() { }

	public TextField(string label) { }

	public TextField(string label, int maxLength, bool multiline, bool isPasswordField, char maskChar) { }

	public bool get_multiline() { }

	private TextInput get_textInput() { }

	public override string get_value() { }

	[EventInterest(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(FocusOutEvent)})]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	internal override void OnViewDataReady() { }

	public void set_multiline(bool value) { }

	public override void set_value(string value) { }

	public override void SetValueWithoutNotify(string newValue) { }

	protected override string StringToValue(string str) { }

	internal override void UpdateTextFromValue() { }

	protected override string ValueToString(string value) { }

}

