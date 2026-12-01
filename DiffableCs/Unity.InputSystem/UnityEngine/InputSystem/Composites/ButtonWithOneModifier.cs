namespace UnityEngine.InputSystem.Composites;

public class ButtonWithOneModifier
{
	public enum WhichSideWins : int
	{
		Neither = null,
		Positive = null,
		Negative = null,
	}

	public int modifier; //Field offset: 0x10
	public int button; //Field offset: 0x14
	public bool overrideModifiersNeedToBePressedFirst; //Field offset: 0x18
	public ModifiersOrder modifiersOrder; //Field offset: 0x1C

	public ButtonWithOneModifier() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	protected override void FinishSetup(ref InputBindingCompositeContext context) { }

	private bool ModifierIsPressed(ref InputBindingCompositeContext context) { }

	public override float ReadValue(ref InputBindingCompositeContext context) { }

}

