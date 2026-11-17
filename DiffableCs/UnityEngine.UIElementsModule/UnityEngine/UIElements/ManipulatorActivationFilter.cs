namespace UnityEngine.UIElements;

public struct ManipulatorActivationFilter : T
{
	[CompilerGenerated]
	private MouseButton <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private int <clickCount>k__BackingField; //Field offset: 0x8

	public MouseButton button
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int clickCount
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

	public override bool Equals(object obj) { }

	public bool Equals(ManipulatorActivationFilter other) { }

	[CompilerGenerated]
	[IsReadOnly]
	public MouseButton get_button() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_clickCount() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EventModifiers get_modifiers() { }

	public override int GetHashCode() { }

	private bool HasModifiers(IPointerEvent e) { }

	public bool Matches(IPointerEvent e) { }

	private bool MatchModifiers(bool alt, bool ctrl, bool shift, bool command) { }

	[CompilerGenerated]
	public void set_button(MouseButton value) { }

}

