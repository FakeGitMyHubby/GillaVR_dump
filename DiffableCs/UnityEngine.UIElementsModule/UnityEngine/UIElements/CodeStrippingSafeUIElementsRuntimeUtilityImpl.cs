namespace UnityEngine.UIElements;

internal class CodeStrippingSafeUIElementsRuntimeUtilityImpl : IEnumerator<TOutput>, T
{

	public Object activeEventSystem
	{
		 get { } //Length: 136
	}

	public int s_ResolvedSortingIndexMax
	{
		 get { } //Length: 88
	}

	private int UnityEngine.UIElements.CodeStrippingSafeUIElementsRuntimeUtility.s_DoubleClickTime
	{
		 get { } //Length: 136
	}

	public CodeStrippingSafeUIElementsRuntimeUtilityImpl() { }

	public void AddOnCreatePanelAction(Action<IRuntimePanel> action) { }

	public Object get_activeEventSystem() { }

	public int get_s_ResolvedSortingIndexMax() { }

	public Camera GetCameraWithSoftPointerCapture(int pointerId) { }

	public void GetCapturingElement(int pointerId, out IRuntimePanel panel, out IEventHandler element) { }

	public IRuntimePanel GetPlayerPanelWithSoftPointerCapture(int pointerId) { }

	public Vector3 GetPointerDeltaPosition(int pointerId, ContextType contextType, Vector3 newPosition) { }

	public int GetPressedButtons(int pointerId) { }

	public List<IRuntimePanel> GetSortedPlayerPanelsInternal() { }

	public IPanelComponent GetWorldSpacePanelComponentWithSoftPointerCapture(int pointerId) { }

	public bool HasActiveDocuments() { }

	public void PressButton(int pointerId, int buttonId) { }

	public void RegisterEventSystem(Object eventSystem) { }

	public void ReleaseButton(int pointerId, int buttonId) { }

	public void RemoveOnCreatePanelAction(Action<IRuntimePanel> action) { }

	private int UnityEngine.UIElements.CodeStrippingSafeUIElementsRuntimeUtility.get_s_DoubleClickTime() { }

	private Vector3 UnityEngine.UIElements.CodeStrippingSafeUIElementsRuntimeUtility.PanelToScreenBottomLeftPosition(Vector2 mousePosition, int targetDisplay) { }

	private bool UnityEngine.UIElements.CodeStrippingSafeUIElementsRuntimeUtility.TryPick(IRuntimePanel panel, int pointerId, Vector2 screenPosition, Vector2 delta, Nullable<int> targetDisplay, out bool captured) { }

	private bool UnityEngine.UIElements.CodeStrippingSafeUIElementsRuntimeUtility.TryPickWithCapture(int pointerId, Ray worldRay, float maxDistance, int layerMask, out Collider collider, out IPanelComponent panelComponent, out IEventHandler elementUnderPointer, out float distance, out bool captured) { }

	public void UnregisterEventSystem(Object eventSystem) { }

}

