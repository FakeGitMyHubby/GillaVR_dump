namespace Unity.XR.Oculus.Input;

public class OculusRemote : InputDevice
{
	private ButtonControl <back>k__BackingField; //Field offset: 0x188
	private ButtonControl <start>k__BackingField; //Field offset: 0x190
	private Vector2Control <touchpad>k__BackingField; //Field offset: 0x198

	public ButtonControl back
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl start
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control touchpad
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OculusRemote() { }

	protected override void FinishSetup() { }

	public ButtonControl get_back() { }

	public ButtonControl get_start() { }

	public Vector2Control get_touchpad() { }

	protected void set_back(ButtonControl value) { }

	protected void set_start(ButtonControl value) { }

	protected void set_touchpad(Vector2Control value) { }

}

