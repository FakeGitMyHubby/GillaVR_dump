namespace UnityEngine.InputSystem;

public class PressureSensor : Sensor
{
	private static PressureSensor <current>k__BackingField; //Field offset: 0x0
	private AxisControl <atmosphericPressure>k__BackingField; //Field offset: 0x188

	public AxisControl atmosphericPressure
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static PressureSensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public PressureSensor() { }

	protected override void FinishSetup() { }

	public AxisControl get_atmosphericPressure() { }

	public static PressureSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_atmosphericPressure(AxisControl value) { }

	private static void set_current(PressureSensor value) { }

}

