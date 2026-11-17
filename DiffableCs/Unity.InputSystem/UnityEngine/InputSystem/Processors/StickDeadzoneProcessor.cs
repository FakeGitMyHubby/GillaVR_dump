namespace UnityEngine.InputSystem.Processors;

public class StickDeadzoneProcessor
{
	public float min; //Field offset: 0x10
	public float max; //Field offset: 0x14

	private float maxOrDefault
	{
		 get { } //Length: 112
	}

	private float minOrDefault
	{
		 get { } //Length: 112
	}

	public StickDeadzoneProcessor() { }

	private float get_maxOrDefault() { }

	private float get_minOrDefault() { }

	private float GetDeadZoneAdjustedValue(float value) { }

	public override Vector2 Process(Vector2 value, InputControl control = null) { }

	public override string ToString() { }

}

