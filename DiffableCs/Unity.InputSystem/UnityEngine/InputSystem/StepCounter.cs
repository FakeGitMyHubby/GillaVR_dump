namespace UnityEngine.InputSystem;

[InputControlLayout(displayName = "Step Counter")]
public class StepCounter : Sensor
{
	[CompilerGenerated]
	private static StepCounter <current>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IntegerControl <stepCounter>k__BackingField; //Field offset: 0x188

	public static StepCounter current
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 88
	}

	[InputControl(displayName = "Step Counter", noisy = True)]
	public IntegerControl stepCounter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 16
	}

	public StepCounter() { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public static StepCounter get_current() { }

	[CompilerGenerated]
	public IntegerControl get_stepCounter() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	[CompilerGenerated]
	private static void set_current(StepCounter value) { }

	[CompilerGenerated]
	protected void set_stepCounter(IntegerControl value) { }

}

