namespace UnityEngine.InputSystem.Composites;

public class Vector3Composite
{
	public enum Mode : int
	{
		Analog = null,
		DigitalNormalized = null,
		Digital = null,
	}

	public int up; //Field offset: 0x10
	public int down; //Field offset: 0x14
	public int left; //Field offset: 0x18
	public int right; //Field offset: 0x1C
	public int forward; //Field offset: 0x20
	public int backward; //Field offset: 0x24
	public Mode mode; //Field offset: 0x28

	public Vector3Composite() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	public override Vector3 ReadValue(ref InputBindingCompositeContext context) { }

}

