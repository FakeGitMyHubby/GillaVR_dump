namespace UnityEngine.InputSystem;

public class LinearAccelerationSensor : Sensor
{
	private static LinearAccelerationSensor <current>k__BackingField; //Field offset: 0x0
	private Vector3Control <acceleration>k__BackingField; //Field offset: 0x188

	public Vector3Control acceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static LinearAccelerationSensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public LinearAccelerationSensor() { }

	protected override void FinishSetup() { }

	public Vector3Control get_acceleration() { }

	public static LinearAccelerationSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_acceleration(Vector3Control value) { }

	private static void set_current(LinearAccelerationSensor value) { }

}

