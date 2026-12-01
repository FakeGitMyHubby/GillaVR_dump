namespace UnityEngine.InputSystem;

public class ProximitySensor : Sensor
{
	private static ProximitySensor <current>k__BackingField; //Field offset: 0x0
	private AxisControl <distance>k__BackingField; //Field offset: 0x188

	public static ProximitySensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public AxisControl distance
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ProximitySensor() { }

	protected override void FinishSetup() { }

	public static ProximitySensor get_current() { }

	public AxisControl get_distance() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(ProximitySensor value) { }

	protected void set_distance(AxisControl value) { }

}

