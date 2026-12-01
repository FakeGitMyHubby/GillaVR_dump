namespace UnityEngine.InputSystem;

public class HingeAngle : Sensor
{
	private static HingeAngle <current>k__BackingField; //Field offset: 0x0
	private AxisControl <angle>k__BackingField; //Field offset: 0x188

	public AxisControl angle
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public static HingeAngle current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public HingeAngle() { }

	protected override void FinishSetup() { }

	public AxisControl get_angle() { }

	public static HingeAngle get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	protected void set_angle(AxisControl value) { }

	private static void set_current(HingeAngle value) { }

}

