namespace UnityEngine.InputSystem;

public class LightSensor : Sensor
{
	private static LightSensor <current>k__BackingField; //Field offset: 0x0
	private AxisControl <lightLevel>k__BackingField; //Field offset: 0x188

	public static LightSensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public AxisControl lightLevel
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public LightSensor() { }

	protected override void FinishSetup() { }

	public static LightSensor get_current() { }

	public AxisControl get_lightLevel() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(LightSensor value) { }

	protected void set_lightLevel(AxisControl value) { }

}

