namespace UnityEngine.InputSystem;

[InputControlLayout(displayName = "Light")]
public class LightSensor : Sensor
{
	[CompilerGenerated]
	private static LightSensor <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AxisControl <lightLevel>k__BackingField; //Field offset: 0x188

	public static LightSensor current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	[InputControl(displayName = "Light Level", noisy = True)]
	public AxisControl lightLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public LightSensor() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public static LightSensor get_current() { }

	[CompilerGenerated]
	public AxisControl get_lightLevel() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	private static void set_current(LightSensor value) { }

	[CompilerGenerated]
	protected void set_lightLevel(AxisControl value) { }

}

