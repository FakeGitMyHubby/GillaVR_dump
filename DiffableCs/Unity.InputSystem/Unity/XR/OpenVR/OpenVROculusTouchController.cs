namespace Unity.XR.OpenVR;

public class OpenVROculusTouchController : XRControllerWithRumble
{
	private Vector2Control <thumbstick>k__BackingField; //Field offset: 0x1A8
	private AxisControl <trigger>k__BackingField; //Field offset: 0x1B0
	private AxisControl <grip>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <primaryButton>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <secondaryButton>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <thumbstickClicked>k__BackingField; //Field offset: 0x1E0
	private ButtonControl <thumbstickTouched>k__BackingField; //Field offset: 0x1E8
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1F0
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1F8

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

	public ButtonControl secondaryButton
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

	public OpenVROculusTouchController() { }

	protected override void FinishSetup() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	public AxisControl get_grip() { }

	public ButtonControl get_gripPressed() { }

	public ButtonControl get_primaryButton() { }

	public ButtonControl get_secondaryButton() { }

	public Vector2Control get_thumbstick() { }

	public ButtonControl get_thumbstickClicked() { }

	public ButtonControl get_thumbstickTouched() { }

	public AxisControl get_trigger() { }

	public ButtonControl get_triggerPressed() { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_grip(AxisControl value) { }

	protected void set_gripPressed(ButtonControl value) { }

	protected void set_primaryButton(ButtonControl value) { }

	protected void set_secondaryButton(ButtonControl value) { }

	protected void set_thumbstick(Vector2Control value) { }

	protected void set_thumbstickClicked(ButtonControl value) { }

	protected void set_thumbstickTouched(ButtonControl value) { }

	protected void set_trigger(AxisControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

}

