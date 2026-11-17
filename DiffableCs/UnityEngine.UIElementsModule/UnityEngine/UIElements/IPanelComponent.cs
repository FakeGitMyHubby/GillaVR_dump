namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
public interface IPanelComponent
{

	internal int creationIndex
	{
		 get { } //Length: 0
	}

	internal VisualElementFocusRing focusRing
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public GameObject gameObject
	{
		 get { } //Length: 0
	}

	public PanelSettings panelSettings
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IPanelComponent parentUI
	{
		 get { } //Length: 0
	}

	public Pivot pivot
	{
		 get { } //Length: 0
	}

	public PivotReferenceSize pivotReferenceSize
	{
		 get { } //Length: 0
	}

	public Position position
	{
		 get { } //Length: 0
	}

	internal int softPointerCaptures
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float sortingOrder
	{
		 get { } //Length: 0
	}

	public Vector2 worldSpaceSize
	{
		 get { } //Length: 0
	}

	public WorldSpaceSizeMode worldSpaceSizeMode
	{
		 get { } //Length: 0
	}

	internal int get_creationIndex() { }

	internal VisualElementFocusRing get_focusRing() { }

	public GameObject get_gameObject() { }

	public PanelSettings get_panelSettings() { }

	public IPanelComponent get_parentUI() { }

	public Pivot get_pivot() { }

	public PivotReferenceSize get_pivotReferenceSize() { }

	public Position get_position() { }

	internal int get_softPointerCaptures() { }

	public float get_sortingOrder() { }

	public Vector2 get_worldSpaceSize() { }

	public WorldSpaceSizeMode get_worldSpaceSizeMode() { }

	internal IRuntimePanel GetContainerPanel() { }

	internal Vector3 GetPanelPosition(IEventHandler pickedElement, Ray worldRay) { }

	internal IEventHandler GetRoot() { }

	internal VisualElement GetRootVisualElement() { }

	public void PerformUpdate() { }

	public void PerformValidation(bool forced) { }

	internal void set_focusRing(VisualElementFocusRing value) { }

	public void set_panelSettings(PanelSettings value) { }

	internal void set_softPointerCaptures(int value) { }

	internal void SetComponentEnabled(bool enabled) { }

}

