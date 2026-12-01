namespace UnityEngine.XR.WindowsMR.Input;

public class WMRSpatialController : XRControllerWithRumble
{
	private Vector2Control <joystick>k__BackingField; //Field offset: 0x1A8
	private Vector2Control <touchpad>k__BackingField; //Field offset: 0x1B0
	private AxisControl <grip>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <menu>k__BackingField; //Field offset: 0x1C8
	private AxisControl <trigger>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <joystickClicked>k__BackingField; //Field offset: 0x1E0
	private ButtonControl <touchpadClicked>k__BackingField; //Field offset: 0x1E8
	private ButtonControl <touchpadTouched>k__BackingField; //Field offset: 0x1F0
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1F8
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x200
	private AxisControl <batteryLevel>k__BackingField; //Field offset: 0x208
	private AxisControl <sourceLossRisk>k__BackingField; //Field offset: 0x210
	private Vector3Control <sourceLossMitigationDirection>k__BackingField; //Field offset: 0x218
	private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x220
	private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x228

	public AxisControl batteryLevel
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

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

	public ButtonControl joystickClicked
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl menu
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control pointerPosition
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public QuaternionControl pointerRotation
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control sourceLossMitigationDirection
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl sourceLossRisk
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control touchpad
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl touchpadClicked
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl touchpadTouched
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

	public WMRSpatialController() { }

	protected override void FinishSetup() { }

	public AxisControl get_batteryLevel() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	public AxisControl get_grip() { }

	public ButtonControl get_gripPressed() { }

	public Vector2Control get_joystick() { }

	public ButtonControl get_joystickClicked() { }

	public ButtonControl get_menu() { }

	public Vector3Control get_pointerPosition() { }

	public QuaternionControl get_pointerRotation() { }

	public Vector3Control get_sourceLossMitigationDirection() { }

	public AxisControl get_sourceLossRisk() { }

	public Vector2Control get_touchpad() { }

	public ButtonControl get_touchpadClicked() { }

	public ButtonControl get_touchpadTouched() { }

	public AxisControl get_trigger() { }

	public ButtonControl get_triggerPressed() { }

	protected void set_batteryLevel(AxisControl value) { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_grip(AxisControl value) { }

	protected void set_gripPressed(ButtonControl value) { }

	protected void set_joystick(Vector2Control value) { }

	protected void set_joystickClicked(ButtonControl value) { }

	protected void set_menu(ButtonControl value) { }

	protected void set_pointerPosition(Vector3Control value) { }

	protected void set_pointerRotation(QuaternionControl value) { }

	protected void set_sourceLossMitigationDirection(Vector3Control value) { }

	protected void set_sourceLossRisk(AxisControl value) { }

	protected void set_touchpad(Vector2Control value) { }

	protected void set_touchpadClicked(ButtonControl value) { }

	protected void set_touchpadTouched(ButtonControl value) { }

	protected void set_trigger(AxisControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

}

