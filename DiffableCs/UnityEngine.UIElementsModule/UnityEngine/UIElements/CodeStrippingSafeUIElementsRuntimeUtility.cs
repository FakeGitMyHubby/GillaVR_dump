namespace UnityEngine.UIElements;

internal interface CodeStrippingSafeUIElementsRuntimeUtility
{

	public Object activeEventSystem
	{
		 get { } //Length: 0
	}

	public int s_DoubleClickTime
	{
		 get { } //Length: 0
	}

	public int s_ResolvedSortingIndexMax
	{
		 get { } //Length: 0
	}

	public void AddOnCreatePanelAction(Action<IRuntimePanel> action) { }

	public Object get_activeEventSystem() { }

	public int get_s_DoubleClickTime() { }

	public int get_s_ResolvedSortingIndexMax() { }

	public void GetCapturingElement(int pointerId, out IRuntimePanel panel, out IEventHandler element) { }

	public List<IRuntimePanel> GetSortedPlayerPanelsInternal() { }

	public bool HasActiveDocuments() { }

	public Vector3 PanelToScreenBottomLeftPosition(Vector2 mousePosition, int targetDisplay) { }

	public void RegisterEventSystem(Object eventSystem) { }

	public void RemoveOnCreatePanelAction(Action<IRuntimePanel> action) { }

	public bool TryPick(IRuntimePanel panel, int pointerId, Vector2 screenPosition, Vector2 delta, Nullable<int> targetDisplay, out bool captured) { }

	public bool TryPickWithCapture(int pointerId, Ray worldRay, float maxDistance, int layerMask, out Collider collider, out IPanelComponent panelComponent, out IEventHandler elementUnderPointer, out float distance, out bool captured) { }

	public void UnregisterEventSystem(Object eventSystem) { }

}

