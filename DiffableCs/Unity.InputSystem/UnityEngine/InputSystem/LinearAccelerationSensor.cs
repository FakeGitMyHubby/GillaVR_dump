namespace UnityEngine.InputSystem;

[InputControlLayout(stateType = typeof(LinearAccelerationState), displayName = "Linear Acceleration")]
public class LinearAccelerationSensor : Sensor
{
	[CompilerGenerated]
	private static LinearAccelerationSensor <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3Control <acceleration>k__BackingField; //Field offset: 0x188

	public Vector3Control acceleration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public static LinearAccelerationSensor current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public LinearAccelerationSensor() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public Vector3Control get_acceleration() { }

	[CompilerGenerated]
	public static LinearAccelerationSensor get_current() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	protected void set_acceleration(Vector3Control value) { }

	[CompilerGenerated]
	private static void set_current(LinearAccelerationSensor value) { }

}

