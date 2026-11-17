namespace UnityEngine.InputSystem.Processors;

public class ClampProcessor
{
	public float min; //Field offset: 0x10
	public float max; //Field offset: 0x14

	public ClampProcessor() { }

	public override float Process(float value, InputControl control) { }

	public override string ToString() { }

}

