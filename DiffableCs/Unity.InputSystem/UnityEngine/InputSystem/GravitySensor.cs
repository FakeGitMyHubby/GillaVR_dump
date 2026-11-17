namespace UnityEngine.InputSystem;

[InputControlLayout(stateType = typeof(GravityState), displayName = "Gravity")]
public class GravitySensor : Sensor
{
	[CompilerGenerated]
	private static GravitySensor <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Vector3Control <gravity>k__BackingField; //Field offset: 0x188

	public static GravitySensor current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public Vector3Control gravity
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public GravitySensor() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public static GravitySensor get_current() { }

	[CompilerGenerated]
	public Vector3Control get_gravity() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	private static void set_current(GravitySensor value) { }

	[CompilerGenerated]
	protected void set_gravity(Vector3Control value) { }

}

