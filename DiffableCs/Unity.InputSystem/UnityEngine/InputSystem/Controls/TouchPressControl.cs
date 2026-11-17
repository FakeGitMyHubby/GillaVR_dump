namespace UnityEngine.InputSystem.Controls;

[InputControlLayout(hideInUI = True)]
public class TouchPressControl : ButtonControl
{

	public TouchPressControl() { }

	protected override void FinishSetup() { }

	public override float ReadUnprocessedValueFromState(void* statePtr) { }

	public override void WriteValueIntoState(float value, void* statePtr) { }

}

