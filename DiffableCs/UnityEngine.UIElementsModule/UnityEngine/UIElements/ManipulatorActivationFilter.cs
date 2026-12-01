namespace UnityEngine.UIElements;

public struct ManipulatorActivationFilter : T
{
	private MouseButton <button>k__BackingField; //Field offset: 0x0
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x4
	private int <clickCount>k__BackingField; //Field offset: 0x8

	public MouseButton button
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int clickCount
	{
		 get { } //Length: 8
	}

	public EventModifiers modifiers
	{
		 get { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(ManipulatorActivationFilter other) { }

	public MouseButton get_button() { }

	public int get_clickCount() { }

	public EventModifiers get_modifiers() { }

	public override int GetHashCode() { }

	private bool HasModifiers(IPointerEvent e) { }

	public bool Matches(IPointerEvent e) { }

	private bool MatchModifiers(bool alt, bool ctrl, bool shift, bool command) { }

	public void set_button(MouseButton value) { }

}

