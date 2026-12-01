namespace Unity.XR.Oculus.Input;

public class OculusTrackingReference : TrackedDevice
{
	private IntegerControl <trackingState>k__BackingField; //Field offset: 0x1A8
	private ButtonControl <isTracked>k__BackingField; //Field offset: 0x1B0

	public ButtonControl isTracked
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public IntegerControl trackingState
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OculusTrackingReference() { }

	protected override void FinishSetup() { }

	public ButtonControl get_isTracked() { }

	public IntegerControl get_trackingState() { }

	protected void set_isTracked(ButtonControl value) { }

	protected void set_trackingState(IntegerControl value) { }

}

