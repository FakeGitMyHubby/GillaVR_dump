namespace Unity.XR.Oculus.Input;

public class OculusHMD : XRHMD
{
	private ButtonControl <userPresence>k__BackingField; //Field offset: 0x1D8
	private Vector3Control <deviceAngularVelocity>k__BackingField; //Field offset: 0x1E0
	private Vector3Control <deviceAcceleration>k__BackingField; //Field offset: 0x1E8
	private Vector3Control <deviceAngularAcceleration>k__BackingField; //Field offset: 0x1F0
	private Vector3Control <leftEyeAngularVelocity>k__BackingField; //Field offset: 0x1F8
	private Vector3Control <leftEyeAcceleration>k__BackingField; //Field offset: 0x200
	private Vector3Control <leftEyeAngularAcceleration>k__BackingField; //Field offset: 0x208
	private Vector3Control <rightEyeAngularVelocity>k__BackingField; //Field offset: 0x210
	private Vector3Control <rightEyeAcceleration>k__BackingField; //Field offset: 0x218
	private Vector3Control <rightEyeAngularAcceleration>k__BackingField; //Field offset: 0x220
	private Vector3Control <centerEyeAngularVelocity>k__BackingField; //Field offset: 0x228
	private Vector3Control <centerEyeAcceleration>k__BackingField; //Field offset: 0x230
	private Vector3Control <centerEyeAngularAcceleration>k__BackingField; //Field offset: 0x238

	public Vector3Control centerEyeAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control centerEyeAngularAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control centerEyeAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceAngularAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control leftEyeAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control leftEyeAngularAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control leftEyeAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control rightEyeAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control rightEyeAngularAcceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control rightEyeAngularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl userPresence
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public OculusHMD() { }

	protected override void FinishSetup() { }

	public Vector3Control get_centerEyeAcceleration() { }

	public Vector3Control get_centerEyeAngularAcceleration() { }

	public Vector3Control get_centerEyeAngularVelocity() { }

	public Vector3Control get_deviceAcceleration() { }

	public Vector3Control get_deviceAngularAcceleration() { }

	public Vector3Control get_deviceAngularVelocity() { }

	public Vector3Control get_leftEyeAcceleration() { }

	public Vector3Control get_leftEyeAngularAcceleration() { }

	public Vector3Control get_leftEyeAngularVelocity() { }

	public Vector3Control get_rightEyeAcceleration() { }

	public Vector3Control get_rightEyeAngularAcceleration() { }

	public Vector3Control get_rightEyeAngularVelocity() { }

	public ButtonControl get_userPresence() { }

	protected void set_centerEyeAcceleration(Vector3Control value) { }

	protected void set_centerEyeAngularAcceleration(Vector3Control value) { }

	protected void set_centerEyeAngularVelocity(Vector3Control value) { }

	protected void set_deviceAcceleration(Vector3Control value) { }

	protected void set_deviceAngularAcceleration(Vector3Control value) { }

	protected void set_deviceAngularVelocity(Vector3Control value) { }

	protected void set_leftEyeAcceleration(Vector3Control value) { }

	protected void set_leftEyeAngularAcceleration(Vector3Control value) { }

	protected void set_leftEyeAngularVelocity(Vector3Control value) { }

	protected void set_rightEyeAcceleration(Vector3Control value) { }

	protected void set_rightEyeAngularAcceleration(Vector3Control value) { }

	protected void set_rightEyeAngularVelocity(Vector3Control value) { }

	protected void set_userPresence(ButtonControl value) { }

}

