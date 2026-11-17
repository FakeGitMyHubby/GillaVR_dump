namespace UnityEngine.InputSystem;

[InputControlLayout(displayName = "Ambient Temperature")]
public class AmbientTemperatureSensor : Sensor
{
	[CompilerGenerated]
	private static AmbientTemperatureSensor <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AxisControl <ambientTemperature>k__BackingField; //Field offset: 0x188

	[InputControl(displayName = "Ambient Temperature", noisy = True)]
	public AxisControl ambientTemperature
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public static AmbientTemperatureSensor current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public AmbientTemperatureSensor() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public AxisControl get_ambientTemperature() { }

	[CompilerGenerated]
	public static AmbientTemperatureSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	protected void set_ambientTemperature(AxisControl value) { }

	[CompilerGenerated]
	private static void set_current(AmbientTemperatureSensor value) { }

}

