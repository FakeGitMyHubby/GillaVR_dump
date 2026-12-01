namespace Unity.XR.OpenVR;

public class OpenVRControllerWMR : XRController
{
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1A8
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1B0
	private ButtonControl <touchpadClick>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <touchpadTouch>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <menu>k__BackingField; //Field offset: 0x1D8
	private AxisControl <trigger>k__BackingField; //Field offset: 0x1E0
	private AxisControl <grip>k__BackingField; //Field offset: 0x1E8
	private Vector2Control <touchpad>k__BackingField; //Field offset: 0x1F0
	private Vector2Control <joystick>k__BackingField; //Field offset: 0x1F8

	public Vector3Control deviceAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl grip
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl gripPressed
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control joystick
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl menu
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control touchpad
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl touchpadClick
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl touchpadTouch
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl trigger
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl triggerPressed
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OpenVRControllerWMR() { }

	protected override void FinishSetup() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	public AxisControl get_grip() { }

	public ButtonControl get_gripPressed() { }

	public Vector2Control get_joystick() { }

	public ButtonControl get_menu() { }

	public Vector2Control get_touchpad() { }

	public ButtonControl get_touchpadClick() { }

	public ButtonControl get_touchpadTouch() { }

	public AxisControl get_trigger() { }

	public ButtonControl get_triggerPressed() { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_grip(AxisControl value) { }

	protected void set_gripPressed(ButtonControl value) { }

	protected void set_joystick(Vector2Control value) { }

	protected void set_menu(ButtonControl value) { }

	protected void set_touchpad(Vector2Control value) { }

	protected void set_touchpadClick(ButtonControl value) { }

	protected void set_touchpadTouch(ButtonControl value) { }

	protected void set_trigger(AxisControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

}

