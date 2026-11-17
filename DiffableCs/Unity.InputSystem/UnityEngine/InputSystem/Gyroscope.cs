namespace UnityEngine.InputSystem;

[InputControlLayout(stateType = typeof(GyroscopeState))]
public class Gyroscope : Sensor
{
	[CompilerGenerated]
	private static Gyroscope <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3Control <angularVelocity>k__BackingField; //Field offset: 0x188

	public Vector3Control angularVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public static Gyroscope current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public Gyroscope() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public Vector3Control get_angularVelocity() { }

	[CompilerGenerated]
	public static Gyroscope get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	protected void set_angularVelocity(Vector3Control value) { }

	[CompilerGenerated]
	private static void set_current(Gyroscope value) { }

}

