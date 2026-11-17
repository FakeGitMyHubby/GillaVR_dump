namespace UnityEngine.InputSystem;

[InputControlLayout(displayName = "Pressure")]
public class PressureSensor : Sensor
{
	[CompilerGenerated]
	private static PressureSensor <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AxisControl <atmosphericPressure>k__BackingField; //Field offset: 0x188

	[InputControl(displayName = "Atmospheric Pressure", noisy = True)]
	public AxisControl atmosphericPressure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public static PressureSensor current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public PressureSensor() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public AxisControl get_atmosphericPressure() { }

	[CompilerGenerated]
	public static PressureSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	protected void set_atmosphericPressure(AxisControl value) { }

	[CompilerGenerated]
	private static void set_current(PressureSensor value) { }

}

