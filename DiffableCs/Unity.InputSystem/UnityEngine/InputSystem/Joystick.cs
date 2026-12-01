namespace UnityEngine.InputSystem;

public class Joystick : InputDevice
{
	private static Joystick <current>k__BackingField; //Field offset: 0x0
	private static int s_JoystickCount; //Field offset: 0x8
	private static Joystick[] s_Joysticks; //Field offset: 0x10
	private ButtonControl <trigger>k__BackingField; //Field offset: 0x188
	private StickControl <stick>k__BackingField; //Field offset: 0x190
	private AxisControl <twist>k__BackingField; //Field offset: 0x198
	private Vector2Control <hatswitch>k__BackingField; //Field offset: 0x1A0

	public static ReadOnlyArray<Joystick> all
	{
		 get { } //Length: 128
	}

	public static Joystick current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public Vector2Control hatswitch
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public StickControl stick
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl trigger
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl twist
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Joystick() { }

	protected override void FinishSetup() { }

	public static ReadOnlyArray<Joystick> get_all() { }

	public static Joystick get_current() { }

	public Vector2Control get_hatswitch() { }

	public StickControl get_stick() { }

	public ButtonControl get_trigger() { }

	public AxisControl get_twist() { }

	public override void MakeCurrent() { }

	protected override void OnAdded() { }

	protected override void OnRemoved() { }

	private static void set_current(Joystick value) { }

	protected void set_hatswitch(Vector2Control value) { }

	protected void set_stick(StickControl value) { }

	protected void set_trigger(ButtonControl value) { }

	protected void set_twist(AxisControl value) { }

}

