namespace UnityEngine.InputSystem.Composites;

public class Vector2Composite
{
	public enum ModifiersOrder : int
	{
		Default = null,
		Ordered = null,
		Unordered = null,
	}

	public int up; //Field offset: 0x10
	public int down; //Field offset: 0x14
	public int left; //Field offset: 0x18
	public int right; //Field offset: 0x1C
	public bool normalize; //Field offset: 0x20
	public Mode mode; //Field offset: 0x24

	public Vector2Composite() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	public override Vector2 ReadValue(ref InputBindingCompositeContext context) { }

}

