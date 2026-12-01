namespace UnityEngine.InputSystem;

public class HumiditySensor : Sensor
{
	private static HumiditySensor <current>k__BackingField; //Field offset: 0x0
	private AxisControl <relativeHumidity>k__BackingField; //Field offset: 0x188

	public static HumiditySensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public AxisControl relativeHumidity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public HumiditySensor() { }

	protected override void FinishSetup() { }

	public static HumiditySensor get_current() { }

	public AxisControl get_relativeHumidity() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(HumiditySensor value) { }

	protected void set_relativeHumidity(AxisControl value) { }

}

