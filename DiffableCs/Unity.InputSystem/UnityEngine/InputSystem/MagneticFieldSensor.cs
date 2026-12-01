namespace UnityEngine.InputSystem;

public class MagneticFieldSensor : Sensor
{
	private static MagneticFieldSensor <current>k__BackingField; //Field offset: 0x0
	private Vector3Control <magneticField>k__BackingField; //Field offset: 0x188

	public static MagneticFieldSensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public Vector3Control magneticField
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public MagneticFieldSensor() { }

	protected override void FinishSetup() { }

	public static MagneticFieldSensor get_current() { }

	public Vector3Control get_magneticField() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(MagneticFieldSensor value) { }

	protected void set_magneticField(Vector3Control value) { }

}

