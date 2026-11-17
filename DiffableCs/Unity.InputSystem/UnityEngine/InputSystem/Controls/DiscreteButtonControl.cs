namespace UnityEngine.InputSystem.Controls;

public class DiscreteButtonControl : ButtonControl
{
	public enum Clamp : int
	{
		None = null,
		BeforeNormalize = null,
		AfterNormalize = null,
		ToConstantBeforeNormalize = null,
	}

	public int minValue; //Field offset: 0x140
	public int maxValue; //Field offset: 0x144
	public int wrapAtValue; //Field offset: 0x148
	public int nullValue; //Field offset: 0x14C
	public WriteMode writeMode; //Field offset: 0x150

	public DiscreteButtonControl() { }

	protected override void FinishSetup() { }

	public override float ReadUnprocessedValueFromState(void* statePtr) { }

	public override void WriteValueIntoState(float value, void* statePtr) { }

}

