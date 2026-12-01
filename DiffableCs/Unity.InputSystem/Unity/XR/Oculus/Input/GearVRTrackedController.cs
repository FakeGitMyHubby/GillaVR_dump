namespace Unity.XR.Oculus.Input;

public class GearVRTrackedController : XRController
{
	private Vector2Control <touchpad>k__BackingField; //Field offset: 0x1A8
	private AxisControl <trigger>k__BackingField; //Field offset: 0x1B0
	private ButtonControl <back>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <touchpadClicked>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <touchpadTouched>k__BackingField; //Field offset: 0x1D0
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1D8
	private Vector3Control <deviceAcceleration>k__BackingField; //Field offset: 0x1E0
	private Vector3Control <deviceAngularAcceleration>k__BackingField; //Field offset: 0x1E8

	public ButtonControl back
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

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

	public GearVRTrackedController() { }

	protected override void FinishSetup() { }

	public ButtonControl get_back() { }

	public Vector3Control get_deviceAcceleration() { }

	public Vector3Control get_deviceAngularAcceleration() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector2Control get_touchpad() { }

	public ButtonControl get_touchpadClicked() { }

	public ButtonControl get_touchpadTouched() { }

	public AxisControl get_trigger() { }

	public ButtonControl get_triggerPressed() { }

	protected void set_back(ButtonControl value) { }

	protected void set_deviceAcceleration(Vector3Control value) { }

	protected void set_deviceAngularAcceleration(Vector3Control value) { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_touchpad(Vector2Control value) { }

	protected void set_touchpadClicked(ButtonControl value) { }

	protected void set_touchpadTouched(ButtonControl value) { }

	protected void set_trigger(AxisControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

}

