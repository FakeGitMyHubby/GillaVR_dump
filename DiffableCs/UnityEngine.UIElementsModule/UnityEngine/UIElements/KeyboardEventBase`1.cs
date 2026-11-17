namespace UnityEngine.UIElements;

[EventCategory(6)]
public abstract class KeyboardEventBase`1 : T2
{
	[CompilerGenerated]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private char <character>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private KeyCode <keyCode>k__BackingField; //Field offset: 0x0

	public bool actionKey
	{
		 get { } //Length: 152
	}

	public bool altKey
	{
		 get { } //Length: 12
	}

	public char character
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public bool commandKey
	{
		 get { } //Length: 12
	}

	public bool ctrlKey
	{
		 get { } //Length: 12
	}

	internal bool functionKey
	{
		 get { } //Length: 12
	}

	public KeyCode keyCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public EventModifiers modifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public bool shiftKey
	{
		 get { } //Length: 12
	}

	protected KeyboardEventBase`1() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	public bool get_actionKey() { }

	public bool get_altKey() { }

	[CompilerGenerated]
	public char get_character() { }

	public bool get_commandKey() { }

	public bool get_ctrlKey() { }

	internal bool get_functionKey() { }

	[CompilerGenerated]
	public KeyCode get_keyCode() { }

	[CompilerGenerated]
	public EventModifiers get_modifiers() { }

	public bool get_shiftKey() { }

	public static T GetPooled(char c, KeyCode keyCode, EventModifiers modifiers) { }

	public static T GetPooled(Event systemEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	protected void set_character(char value) { }

	[CompilerGenerated]
	protected void set_keyCode(KeyCode value) { }

	[CompilerGenerated]
	protected void set_modifiers(EventModifiers value) { }

}

