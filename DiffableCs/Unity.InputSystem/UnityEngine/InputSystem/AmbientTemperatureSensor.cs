namespace UnityEngine.InputSystem;

public class AmbientTemperatureSensor : Sensor
{
	private static AmbientTemperatureSensor <current>k__BackingField; //Field offset: 0x0
	private AxisControl <ambientTemperature>k__BackingField; //Field offset: 0x188

	public AxisControl ambientTemperature
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static AmbientTemperatureSensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public AmbientTemperatureSensor() { }

	protected override void FinishSetup() { }

	public AxisControl get_ambientTemperature() { }

	public static AmbientTemperatureSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_ambientTemperature(AxisControl value) { }

	private static void set_current(AmbientTemperatureSensor value) { }

}

