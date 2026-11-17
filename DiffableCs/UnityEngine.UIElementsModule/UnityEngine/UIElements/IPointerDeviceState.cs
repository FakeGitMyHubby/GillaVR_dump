namespace UnityEngine.UIElements;

internal interface IPointerDeviceState
{

	public Camera GetCameraWithSoftPointerCapture(int pointerId) { }

	public IRuntimePanel GetPlayerPanelWithSoftPointerCapture(int pointerId) { }

	public Vector3 GetPointerDeltaPosition(int pointerId, ContextType contextType, Vector3 newPosition) { }

	public int GetPressedButtons(int pointerId) { }

	public IPanelComponent GetWorldSpacePanelComponentWithSoftPointerCapture(int pointerId) { }

	public void PressButton(int pointerId, int buttonId) { }

	public void ReleaseButton(int pointerId, int buttonId) { }

}

