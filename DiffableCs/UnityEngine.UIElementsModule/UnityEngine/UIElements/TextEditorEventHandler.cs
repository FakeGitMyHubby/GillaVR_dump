namespace UnityEngine.UIElements;

internal class TextEditorEventHandler
{
	protected TextElement textElement; //Field offset: 0x10
	protected TextEditingUtilities editingUtilities; //Field offset: 0x18

	protected TextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities) { }

	public virtual void HandleEventBubbleUp(EventBase evt) { }

	public virtual void RegisterCallbacksOnTarget(VisualElement target) { }

	public virtual void UnregisterCallbacksFromTarget(VisualElement target) { }

}

