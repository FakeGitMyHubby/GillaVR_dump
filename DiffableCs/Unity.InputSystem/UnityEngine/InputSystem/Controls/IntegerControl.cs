namespace UnityEngine.InputSystem.Controls;

public class IntegerControl
{

	public IntegerControl() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	public override int ReadUnprocessedValueFromState(void* statePtr) { }

	public override void WriteValueIntoState(int value, void* statePtr) { }

}

