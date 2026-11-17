namespace UnityEngine.XR.OpenXR.Input;

public class PoseControl
{
	[CompilerGenerated]
	private ButtonControl <isTracked>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private IntegerControl <trackingState>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private Vector3Control <position>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private QuaternionControl <rotation>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private Vector3Control <velocity>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private Vector3Control <angularVelocity>k__BackingField; //Field offset: 0x1A0

	[InputControl(offset = 48, noisy = True)]
	[Preserve]
	public Vector3Control angularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[InputControl(offset = 0)]
	[Preserve]
	public ButtonControl isTracked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[InputControl(offset = 8, noisy = True)]
	[Preserve]
	public Vector3Control position
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[InputControl(offset = 20, noisy = True)]
	[Preserve]
	public QuaternionControl rotation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[InputControl(offset = 4)]
	[Preserve]
	public IntegerControl trackingState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[InputControl(offset = 36, noisy = True)]
	[Preserve]
	public Vector3Control velocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public PoseControl() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public Vector3Control get_angularVelocity() { }

	[CompilerGenerated]
	public ButtonControl get_isTracked() { }

	[CompilerGenerated]
	public Vector3Control get_position() { }

	[CompilerGenerated]
	public QuaternionControl get_rotation() { }

	[CompilerGenerated]
	public IntegerControl get_trackingState() { }

	[CompilerGenerated]
	public Vector3Control get_velocity() { }

	public override Pose ReadUnprocessedValueFromState(void* statePtr) { }

	[CompilerGenerated]
	private void set_angularVelocity(Vector3Control value) { }

	[CompilerGenerated]
	private void set_isTracked(ButtonControl value) { }

	[CompilerGenerated]
	private void set_position(Vector3Control value) { }

	[CompilerGenerated]
	private void set_rotation(QuaternionControl value) { }

	[CompilerGenerated]
	private void set_trackingState(IntegerControl value) { }

	[CompilerGenerated]
	private void set_velocity(Vector3Control value) { }

	public override void WriteValueIntoState(Pose value, void* statePtr) { }

}

