namespace UnityEngine.UIElements;

internal class AuthoringChanges
{
	private readonly HashSet<VisualElement> <addedOrMovedElements>k__BackingField; //Field offset: 0x10
	private readonly HashSet<VisualElement> <removedFromPanel>k__BackingField; //Field offset: 0x18
	private readonly HashSet<VisualElement> <styleChanged>k__BackingField; //Field offset: 0x20
	private readonly HashSet<VisualElement> <stylingContextChanged>k__BackingField; //Field offset: 0x28
	private readonly HashSet<VisualElement> <bindingContextChanged>k__BackingField; //Field offset: 0x30

	public HashSet<VisualElement> addedOrMovedElements
	{
		 get { } //Length: 8
	}

	public HashSet<VisualElement> bindingContextChanged
	{
		 get { } //Length: 8
	}

	public HashSet<VisualElement> removedFromPanel
	{
		 get { } //Length: 8
	}

	public HashSet<VisualElement> styleChanged
	{
		 get { } //Length: 8
	}

	public HashSet<VisualElement> stylingContextChanged
	{
		 get { } //Length: 8
	}

	public AuthoringChanges() { }

	public void Clear() { }

	public bool ContainsChanges() { }

	public HashSet<VisualElement> get_addedOrMovedElements() { }

	public HashSet<VisualElement> get_bindingContextChanged() { }

	public HashSet<VisualElement> get_removedFromPanel() { }

	public HashSet<VisualElement> get_styleChanged() { }

	public HashSet<VisualElement> get_stylingContextChanged() { }

}

