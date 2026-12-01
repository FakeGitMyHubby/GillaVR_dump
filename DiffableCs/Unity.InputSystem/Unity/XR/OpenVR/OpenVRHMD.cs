namespace Unity.XR.OpenVR;

public class OpenVRHMD : XRHMD
{
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1D8
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1E0
	private Vector3Control <leftEyeVelocity>k__BackingField; //Field offset: 0x1E8
	private Vector3Control <leftEyeAngularVelocity>k__BackingField; //Field offset: 0x1F0
	private Vector3Control <rightEyeVelocity>k__BackingField; //Field offset: 0x1F8
	private Vector3Control <rightEyeAngularVelocity>k__BackingField; //Field offset: 0x200
	private Vector3Control <centerEyeVelocity>k__BackingField; //Field offset: 0x208
	private Vector3Control <centerEyeAngularVelocity>k__BackingField; //Field offset: 0x210

	public Vector3Control centerEyeAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control centerEyeVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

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

	public Vector3Control leftEyeAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control leftEyeVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control rightEyeAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control rightEyeVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OpenVRHMD() { }

	protected override void FinishSetup() { }

	public Vector3Control get_centerEyeAngularVelocity() { }

	public Vector3Control get_centerEyeVelocity() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_deviceVelocity() { }

	public Vector3Control get_leftEyeAngularVelocity() { }

	public Vector3Control get_leftEyeVelocity() { }

	public Vector3Control get_rightEyeAngularVelocity() { }

	public Vector3Control get_rightEyeVelocity() { }

	protected void set_centerEyeAngularVelocity(Vector3Control value) { }

	protected void set_centerEyeVelocity(Vector3Control value) { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_leftEyeAngularVelocity(Vector3Control value) { }

	protected void set_leftEyeVelocity(Vector3Control value) { }

	protected void set_rightEyeAngularVelocity(Vector3Control value) { }

	protected void set_rightEyeVelocity(Vector3Control value) { }

}

