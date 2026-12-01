namespace UnityEngine.UIElements;

public abstract class BaseFieldMouseDragger
{

	protected BaseFieldMouseDragger() { }

	public abstract void SetDragZone(VisualElement dragElement, Rect hotZone) { }

	public void SetDragZone(VisualElement dragElement) { }

}

