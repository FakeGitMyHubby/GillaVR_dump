namespace UnityEngine.InputSystem.XR;

public class XRHMD : TrackedDevice
{
	private Vector3Control <leftEyePosition>k__BackingField; //Field offset: 0x1A8
	private QuaternionControl <leftEyeRotation>k__BackingField; //Field offset: 0x1B0
	private Vector3Control <rightEyePosition>k__BackingField; //Field offset: 0x1B8
	private QuaternionControl <rightEyeRotation>k__BackingField; //Field offset: 0x1C0
	private Vector3Control <centerEyePosition>k__BackingField; //Field offset: 0x1C8
	private QuaternionControl <centerEyeRotation>k__BackingField; //Field offset: 0x1D0

	public Vector3Control centerEyePosition
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public QuaternionControl centerEyeRotation
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control leftEyePosition
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public QuaternionControl leftEyeRotation
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control rightEyePosition
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public QuaternionControl rightEyeRotation
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public XRHMD() { }

	protected override void FinishSetup() { }

	public Vector3Control get_centerEyePosition() { }

	public QuaternionControl get_centerEyeRotation() { }

	public Vector3Control get_leftEyePosition() { }

	public QuaternionControl get_leftEyeRotation() { }

	public Vector3Control get_rightEyePosition() { }

	public QuaternionControl get_rightEyeRotation() { }

	protected void set_centerEyePosition(Vector3Control value) { }

	protected void set_centerEyeRotation(QuaternionControl value) { }

	protected void set_leftEyePosition(Vector3Control value) { }

	protected void set_leftEyeRotation(QuaternionControl value) { }

	protected void set_rightEyePosition(Vector3Control value) { }

	protected void set_rightEyeRotation(QuaternionControl value) { }

}

