namespace Unity.XR.GoogleVr;

public class DaydreamController : XRController
{
	private Vector2Control <touchpad>k__BackingField; //Field offset: 0x1A8
	private ButtonControl <volumeUp>k__BackingField; //Field offset: 0x1B0
	private ButtonControl <recentered>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <volumeDown>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <recentering>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <app>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <home>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <touchpadClicked>k__BackingField; //Field offset: 0x1E0
	private ButtonControl <touchpadTouched>k__BackingField; //Field offset: 0x1E8
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1F0
	private Vector3Control <deviceAcceleration>k__BackingField; //Field offset: 0x1F8

	public ButtonControl app
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl home
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl recentered
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl recentering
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

	public ButtonControl volumeDown
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl volumeUp
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public DaydreamController() { }

	protected override void FinishSetup() { }

	public ButtonControl get_app() { }

	public Vector3Control get_deviceAcceleration() { }

	public Vector3Control get_deviceVelocity() { }

	public ButtonControl get_home() { }

	public ButtonControl get_recentered() { }

	public ButtonControl get_recentering() { }

	public Vector2Control get_touchpad() { }

	public ButtonControl get_touchpadClicked() { }

	public ButtonControl get_touchpadTouched() { }

	public ButtonControl get_volumeDown() { }

	public ButtonControl get_volumeUp() { }

	protected void set_app(ButtonControl value) { }

	protected void set_deviceAcceleration(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_home(ButtonControl value) { }

	protected void set_recentered(ButtonControl value) { }

	protected void set_recentering(ButtonControl value) { }

	protected void set_touchpad(Vector2Control value) { }

	protected void set_touchpadClicked(ButtonControl value) { }

	protected void set_touchpadTouched(ButtonControl value) { }

	protected void set_volumeDown(ButtonControl value) { }

	protected void set_volumeUp(ButtonControl value) { }

}

