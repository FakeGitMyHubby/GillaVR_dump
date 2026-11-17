namespace UnityEngine.InputSystem;

[InputControlLayout(displayName = "Hinge Angle")]
public class HingeAngle : Sensor
{
	[CompilerGenerated]
	private static HingeAngle <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AxisControl <angle>k__BackingField; //Field offset: 0x188

	public AxisControl angle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public static HingeAngle current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public HingeAngle() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public AxisControl get_angle() { }

	[CompilerGenerated]
	public static HingeAngle get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	protected void set_angle(AxisControl value) { }

	[CompilerGenerated]
	private static void set_current(HingeAngle value) { }

}

