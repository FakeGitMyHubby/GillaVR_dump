namespace UnityEngine.InputSystem.Processors;

public class ScaleProcessor
{
	[Tooltip("Scale factor to multiply incoming float values by.")]
	public float factor; //Field offset: 0x10

	public ScaleProcessor() { }

	public override float Process(float value, InputControl control) { }

	public override string ToString() { }

}

