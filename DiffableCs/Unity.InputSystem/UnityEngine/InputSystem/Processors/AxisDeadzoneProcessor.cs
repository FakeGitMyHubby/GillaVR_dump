namespace UnityEngine.InputSystem.Processors;

public class AxisDeadzoneProcessor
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

	public AxisDeadzoneProcessor() { }

	private float get_maxOrDefault() { }

	private float get_minOrDefault() { }

	public override float Process(float value, InputControl control = null) { }

	public override string ToString() { }

}

