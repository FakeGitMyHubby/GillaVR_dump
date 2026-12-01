namespace UnityEngine.InputSystem;

public class Gyroscope : Sensor
{
	private static Gyroscope <current>k__BackingField; //Field offset: 0x0
	private Vector3Control <angularVelocity>k__BackingField; //Field offset: 0x188

	public Vector3Control angularVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static Gyroscope current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public Gyroscope() { }

	protected override void FinishSetup() { }

	public Vector3Control get_angularVelocity() { }

	public static Gyroscope get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_angularVelocity(Vector3Control value) { }

	private static void set_current(Gyroscope value) { }

}

