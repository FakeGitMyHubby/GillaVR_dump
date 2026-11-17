namespace UnityEngine.UIElements;

internal class PanelComponentList
{
	internal List<IPanelComponent> m_AttachedPanelComponents; //Field offset: 0x10

	public PanelComponentList() { }

	internal void AddToListAndToVisualTree(IPanelComponent panelComponent, VisualElement visualTree, bool ignoreContentContainer, int firstChildIndex = null) { }

	internal void RemoveFromListAndFromVisualTree(IPanelComponent panelComponent) { }

}

