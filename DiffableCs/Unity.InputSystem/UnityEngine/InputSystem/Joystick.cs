namespace UnityEngine.InputSystem;

[InputControlLayout(stateType = typeof(JoystickState), isGenericTypeOfDevice = True)]
public class Joystick : InputDevice
{
	[CompilerGenerated]
	private static Joystick <current>k__BackingField; //Field offset: 0x0
	private static int s_JoystickCount; //Field offset: 0x8
	private static Joystick[] s_Joysticks; //Field offset: 0x10
	[CompilerGenerated]
	private ButtonControl <trigger>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private StickControl <stick>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private AxisControl <twist>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private Vector2Control <hatswitch>k__BackingField; //Field offset: 0x1A0

	public static ReadOnlyArray<Joystick> all
	{
		 get { } //Length: 128
	}

	public static Joystick current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public Vector2Control hatswitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public StickControl stick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public ButtonControl trigger
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public AxisControl twist
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public Joystick() { }

	protected override void FinishSetup() { }

	public static ReadOnlyArray<Joystick> get_all() { }

	[CompilerGenerated]
	public static Joystick get_current() { }

	[CompilerGenerated]
	public Vector2Control get_hatswitch() { }

	[CompilerGenerated]
	public StickControl get_stick() { }

	[CompilerGenerated]
	public ButtonControl get_trigger() { }

	[CompilerGenerated]
	public AxisControl get_twist() { }

	public override void MakeCurrent() { }

	protected override void OnAdded() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	private static void set_current(Joystick value) { }

	[CompilerGenerated]
	protected void set_hatswitch(Vector2Control value) { }

	[CompilerGenerated]
	protected void set_stick(StickControl value) { }

	[CompilerGenerated]
	protected void set_trigger(ButtonControl value) { }

	[CompilerGenerated]
	protected void set_twist(AxisControl value) { }

}

