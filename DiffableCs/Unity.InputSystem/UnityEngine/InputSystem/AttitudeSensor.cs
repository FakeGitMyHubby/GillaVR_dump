namespace UnityEngine.InputSystem;

public class AttitudeSensor : Sensor
{
	private static AttitudeSensor <current>k__BackingField; //Field offset: 0x0
	private QuaternionControl <attitude>k__BackingField; //Field offset: 0x188

	public QuaternionControl attitude
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static AttitudeSensor current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public AttitudeSensor() { }

	protected override void FinishSetup() { }

	public QuaternionControl get_attitude() { }

	public static AttitudeSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_attitude(QuaternionControl value) { }

	private static void set_current(AttitudeSensor value) { }

}

