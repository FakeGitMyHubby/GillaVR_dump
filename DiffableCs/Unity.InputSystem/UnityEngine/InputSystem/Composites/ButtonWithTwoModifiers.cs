namespace UnityEngine.InputSystem.Composites;

public class ButtonWithTwoModifiers
{
	public enum ModifiersOrder : int
	{
		Default = null,
		Ordered = null,
		Unordered = null,
	}

	public int modifier1; //Field offset: 0x10
	public int modifier2; //Field offset: 0x14
	public int button; //Field offset: 0x18
	public bool overrideModifiersNeedToBePressedFirst; //Field offset: 0x1C
	public ModifiersOrder modifiersOrder; //Field offset: 0x20

	public ButtonWithTwoModifiers() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	protected override void FinishSetup(ref InputBindingCompositeContext context) { }

	private bool ModifiersArePressed(ref InputBindingCompositeContext context) { }

	public override float ReadValue(ref InputBindingCompositeContext context) { }

}

