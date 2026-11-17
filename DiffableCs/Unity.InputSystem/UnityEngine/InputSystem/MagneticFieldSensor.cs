namespace UnityEngine.InputSystem;

[InputControlLayout(displayName = "Magnetic Field")]
public class MagneticFieldSensor : Sensor
{
	[CompilerGenerated]
	private static MagneticFieldSensor <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3Control <magneticField>k__BackingField; //Field offset: 0x188

	public static MagneticFieldSensor current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	[InputControl(displayName = "Magnetic Field", noisy = True)]
	public Vector3Control magneticField
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public MagneticFieldSensor() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public static MagneticFieldSensor get_current() { }

	[CompilerGenerated]
	public Vector3Control get_magneticField() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	private static void set_current(MagneticFieldSensor value) { }

	[CompilerGenerated]
	protected void set_magneticField(Vector3Control value) { }

}

