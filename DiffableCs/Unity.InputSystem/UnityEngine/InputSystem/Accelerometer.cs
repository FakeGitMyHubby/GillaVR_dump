namespace UnityEngine.InputSystem;

public class Accelerometer : Sensor
{
	private static Accelerometer <current>k__BackingField; //Field offset: 0x0
	private Vector3Control <acceleration>k__BackingField; //Field offset: 0x188

	public Vector3Control acceleration
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static Accelerometer current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public Accelerometer() { }

	protected override void FinishSetup() { }

	public Vector3Control get_acceleration() { }

	public static Accelerometer get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_acceleration(Vector3Control value) { }

	private static void set_current(Accelerometer value) { }

}

