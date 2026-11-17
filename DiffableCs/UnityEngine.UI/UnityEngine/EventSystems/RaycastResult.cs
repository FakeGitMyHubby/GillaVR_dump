namespace UnityEngine.EventSystems;

public struct RaycastResult
{
	private GameObject m_GameObject; //Field offset: 0x0
	public BaseRaycaster module; //Field offset: 0x8
	public float distance; //Field offset: 0x10
	public float index; //Field offset: 0x14
	public int depth; //Field offset: 0x18
	public int sortingGroupID; //Field offset: 0x1C
	public int sortingGroupOrder; //Field offset: 0x20
	public int sortingLayer; //Field offset: 0x24
	public int sortingOrder; //Field offset: 0x28
	public Vector3 origin; //Field offset: 0x2C
	public Vector3 worldPosition; //Field offset: 0x38
	public Vector3 worldNormal; //Field offset: 0x44
	public Vector2 screenPosition; //Field offset: 0x50
	public int displayIndex; //Field offset: 0x58
	public IPanelComponent panelComponent; //Field offset: 0x60
	internal IEventHandler m_element; //Field offset: 0x68

	[Obsolete("RaycastResult.document is obsolete. Use RaycastResult.panelComponent instead.")]
	public UIDocument document
	{
		 get { } //Length: 96
		 set { } //Length: 8
	}

	public VisualElement element
	{
		 get { } //Length: 120
		 set { } //Length: 8
	}

	public GameObject gameObject
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isValid
	{
		 get { } //Length: 152
	}

	public void Clear() { }

	public UIDocument get_document() { }

	public VisualElement get_element() { }

	public GameObject get_gameObject() { }

	public bool get_isValid() { }

	public void set_document(UIDocument value) { }

	public void set_element(VisualElement value) { }

	public void set_gameObject(GameObject value) { }

	public override string ToString() { }

}

