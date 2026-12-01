namespace Unity.XR.OpenVR;

public class ViveTracker : TrackedDevice
{
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1A8
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1B0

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

	public ViveTracker() { }

	protected override void FinishSetup() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

}

