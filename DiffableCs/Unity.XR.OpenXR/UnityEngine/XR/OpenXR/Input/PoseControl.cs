namespace UnityEngine.XR.OpenXR.Input;

public class PoseControl
{
	private ButtonControl <isTracked>k__BackingField; //Field offset: 0x178
	private IntegerControl <trackingState>k__BackingField; //Field offset: 0x180
	private Vector3Control <position>k__BackingField; //Field offset: 0x188
	private QuaternionControl <rotation>k__BackingField; //Field offset: 0x190
	private Vector3Control <velocity>k__BackingField; //Field offset: 0x198
	private Vector3Control <angularVelocity>k__BackingField; //Field offset: 0x1A0

	public Vector3Control angularVelocity
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public ButtonControl isTracked
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public Vector3Control position
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public QuaternionControl rotation
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public IntegerControl trackingState
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public Vector3Control velocity
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public PoseControl() { }

	protected override void FinishSetup() { }

	public Vector3Control get_angularVelocity() { }

	public ButtonControl get_isTracked() { }

	public Vector3Control get_position() { }

	public QuaternionControl get_rotation() { }

	public IntegerControl get_trackingState() { }

	public Vector3Control get_velocity() { }

	public override Pose ReadUnprocessedValueFromState(void* statePtr) { }

	private void set_angularVelocity(Vector3Control value) { }

	private void set_isTracked(ButtonControl value) { }

	private void set_position(Vector3Control value) { }

	private void set_rotation(QuaternionControl value) { }

	private void set_trackingState(IntegerControl value) { }

	private void set_velocity(Vector3Control value) { }

	public override void WriteValueIntoState(Pose value, void* statePtr) { }

}

