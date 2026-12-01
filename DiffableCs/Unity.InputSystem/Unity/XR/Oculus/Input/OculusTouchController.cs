namespace Unity.XR.Oculus.Input;

public class OculusTouchController : XRControllerWithRumble
{
	private Vector2Control <thumbstick>k__BackingField; //Field offset: 0x1A8
	private AxisControl <trigger>k__BackingField; //Field offset: 0x1B0
	private AxisControl <grip>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <primaryButton>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <secondaryButton>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <start>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <thumbstickClicked>k__BackingField; //Field offset: 0x1E0
	private ButtonControl <primaryTouched>k__BackingField; //Field offset: 0x1E8
	private ButtonControl <secondaryTouched>k__BackingField; //Field offset: 0x1F0
	private AxisControl <triggerTouched>k__BackingField; //Field offset: 0x1F8
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x200
	private ButtonControl <thumbstickTouched>k__BackingField; //Field offset: 0x208
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x210
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x218
	private Vector3Control <deviceAcceleration>k__BackingField; //Field offset: 0x220
	private Vector3Control <deviceAngularAcceleration>k__BackingField; //Field offset: 0x228

	public Vector3Control deviceAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceAngularAcceleration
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

	public ButtonControl primaryButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl primaryTouched
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl secondaryButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl secondaryTouched
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl start
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control thumbstick
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl thumbstickClicked
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl thumbstickTouched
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

	public AxisControl triggerTouched
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OculusTouchController() { }

	protected override void FinishSetup() { }

	public Vector3Control get_deviceAcceleration() { }

	public Vector3Control get_deviceAngularAcceleration() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	public AxisControl get_grip() { }

	public ButtonControl get_gripPressed() { }

	public ButtonControl get_primaryButton() { }

	public ButtonControl get_primaryTouched() { }

	public ButtonControl get_secondaryButton() { }

	public ButtonControl get_secondaryTouched() { }

	public ButtonControl get_start() { }

	public Vector2Control get_thumbstick() { }

	public ButtonControl get_thumbstickClicked() { }

	public ButtonControl get_thumbstickTouched() { }

	public AxisControl get_trigger() { }

	public ButtonControl get_triggerPressed() { }

	public AxisControl get_triggerTouched() { }

	protected void set_deviceAcceleration(Vector3Control value) { }

	protected void set_deviceAngularAcceleration(Vector3Control value) { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_grip(AxisControl value) { }

	protected void set_gripPressed(ButtonControl value) { }

	protected void set_primaryButton(ButtonControl value) { }

	protected void set_primaryTouched(ButtonControl value) { }

	protected void set_secondaryButton(ButtonControl value) { }

	protected void set_secondaryTouched(ButtonControl value) { }

	protected void set_start(ButtonControl value) { }

	protected void set_thumbstick(Vector2Control value) { }

	protected void set_thumbstickClicked(ButtonControl value) { }

	protected void set_thumbstickTouched(ButtonControl value) { }

	protected void set_trigger(AxisControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

	protected void set_triggerTouched(AxisControl value) { }

}

