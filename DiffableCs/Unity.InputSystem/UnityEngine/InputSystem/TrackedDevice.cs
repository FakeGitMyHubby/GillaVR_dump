namespace UnityEngine.InputSystem;

public class TrackedDevice : InputDevice
{
	private IntegerControl <trackingState>k__BackingField; //Field offset: 0x188
	private ButtonControl <isTracked>k__BackingField; //Field offset: 0x190
	private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x198
	private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x1A0

	public Vector3Control devicePosition
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public QuaternionControl deviceRotation
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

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

	public TrackedDevice() { }

	protected override void FinishSetup() { }

	public Vector3Control get_devicePosition() { }

	public QuaternionControl get_deviceRotation() { }

	public ButtonControl get_isTracked() { }

	public IntegerControl get_trackingState() { }

	protected void set_devicePosition(Vector3Control value) { }

	protected void set_deviceRotation(QuaternionControl value) { }

	protected void set_isTracked(ButtonControl value) { }

	protected void set_trackingState(IntegerControl value) { }

}

