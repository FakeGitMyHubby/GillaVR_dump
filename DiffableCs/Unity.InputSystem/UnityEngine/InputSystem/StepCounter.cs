namespace UnityEngine.InputSystem;

public class StepCounter : Sensor
{
	private static StepCounter <current>k__BackingField; //Field offset: 0x0
	private IntegerControl <stepCounter>k__BackingField; //Field offset: 0x188

	public static StepCounter current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public IntegerControl stepCounter
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public StepCounter() { }

	protected override void FinishSetup() { }

	public static StepCounter get_current() { }

	public IntegerControl get_stepCounter() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(StepCounter value) { }

	protected void set_stepCounter(IntegerControl value) { }

}

