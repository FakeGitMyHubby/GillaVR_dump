namespace UnityEngine.UIElements;

public abstract class KeyboardEventBase`1 : IEnumerable<ActionEventPtr>
{
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	private char <character>k__BackingField; //Field offset: 0x0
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
		 get { } //Length: 8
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
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public EventModifiers modifiers
	{
		 get { } //Length: 8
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

	public char get_character() { }

	public bool get_commandKey() { }

	public bool get_ctrlKey() { }

	internal bool get_functionKey() { }

	public KeyCode get_keyCode() { }

	public EventModifiers get_modifiers() { }

	public bool get_shiftKey() { }

	public static TUserArgsType GetPooled(char c, KeyCode keyCode, EventModifiers modifiers) { }

	public static TUserArgsType GetPooled(Event systemEvent) { }

	protected override void Init() { }

	private void LocalInit() { }

	protected void set_character(char value) { }

	protected void set_keyCode(KeyCode value) { }

	protected void set_modifiers(EventModifiers value) { }

}

