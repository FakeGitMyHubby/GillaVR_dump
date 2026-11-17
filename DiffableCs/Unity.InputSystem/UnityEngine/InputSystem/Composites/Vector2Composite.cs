namespace UnityEngine.InputSystem.Composites;

[DisplayName("Up/Down/Left/Right Composite")]
[DisplayStringFormat("{up}/{left}/{down}/{right}")]
public class Vector2Composite
{
	public enum ModifiersOrder : int
	{
		Default = null,
		Ordered = null,
		Unordered = null,
	}

	[InputControl(layout = "Axis")]
	public int up; //Field offset: 0x10
	[InputControl(layout = "Axis")]
	public int down; //Field offset: 0x14
	[InputControl(layout = "Axis")]
	public int left; //Field offset: 0x18
	[InputControl(layout = "Axis")]
	public int right; //Field offset: 0x1C
	[Obsolete("Use Mode.DigitalNormalized with 'mode' instead")]
	public bool normalize; //Field offset: 0x20
	public Mode mode; //Field offset: 0x24

	public Vector2Composite() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	public override Vector2 ReadValue(ref InputBindingCompositeContext context) { }

}

