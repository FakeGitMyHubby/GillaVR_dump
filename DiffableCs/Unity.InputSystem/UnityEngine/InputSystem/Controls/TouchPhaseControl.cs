namespace UnityEngine.InputSystem.Controls;

[InputControlLayout(hideInUI = True)]
public class TouchPhaseControl
{

	public TouchPhaseControl() { }

	public override TouchPhase ReadUnprocessedValueFromState(void* statePtr) { }

	public override void WriteValueIntoState(TouchPhase value, void* statePtr) { }

}

