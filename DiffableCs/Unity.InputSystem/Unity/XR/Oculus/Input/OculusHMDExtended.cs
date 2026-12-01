namespace Unity.XR.Oculus.Input;

public class OculusHMDExtended : OculusHMD
{
	private ButtonControl <back>k__BackingField; //Field offset: 0x240
	private Vector2Control <touchpad>k__BackingField; //Field offset: 0x248

	public ButtonControl back
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control touchpad
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OculusHMDExtended() { }

	protected override void FinishSetup() { }

	public ButtonControl get_back() { }

	public Vector2Control get_touchpad() { }

	protected void set_back(ButtonControl value) { }

	protected void set_touchpad(Vector2Control value) { }

}

