namespace UnityEngine.InputSystem;

public class GravitySensor : Sensor
{
	private static GravitySensor <current>k__BackingField; //Field offset: 0x0
	private Vector3Control <gravity>k__BackingField; //Field offset: 0x188

	public static GravitySensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public Vector3Control gravity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public GravitySensor() { }

	protected override void FinishSetup() { }

	public static GravitySensor get_current() { }

	public Vector3Control get_gravity() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(GravitySensor value) { }

	protected void set_gravity(Vector3Control value) { }

}

