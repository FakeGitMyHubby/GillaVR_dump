namespace Unity.XR.OpenVR;

public class ViveWand : XRControllerWithRumble
{
	private AxisControl <grip>k__BackingField; //Field offset: 0x1A8
	private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1B0
	private ButtonControl <primary>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <trackpadPressed>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <trackpadTouched>k__BackingField; //Field offset: 0x1C8
	private Vector2Control <trackpad>k__BackingField; //Field offset: 0x1D0
	private AxisControl <trigger>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1E0
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1E8
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1F0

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

	public ButtonControl primary
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control trackpad
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl trackpadPressed
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl trackpadTouched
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

	public ViveWand() { }

	protected override void FinishSetup() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	public AxisControl get_grip() { }

	public ButtonControl get_gripPressed() { }

	public ButtonControl get_primary() { }

	public Vector2Control get_trackpad() { }

	public ButtonControl get_trackpadPressed() { }

	public ButtonControl get_trackpadTouched() { }

	public AxisControl get_trigger() { }

	public ButtonControl get_triggerPressed() { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_grip(AxisControl value) { }

	protected void set_gripPressed(ButtonControl value) { }

	protected void set_primary(ButtonControl value) { }

	protected void set_trackpad(Vector2Control value) { }

	protected void set_trackpadPressed(ButtonControl value) { }

	protected void set_trackpadTouched(ButtonControl value) { }

	protected void set_trigger(AxisControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

}

