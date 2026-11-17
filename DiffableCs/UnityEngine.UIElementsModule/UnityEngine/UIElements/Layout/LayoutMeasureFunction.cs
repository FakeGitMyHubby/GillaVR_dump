namespace UnityEngine.UIElements.Layout;

internal delegate LayoutMeasureFunction
{

	public LayoutMeasureFunction(object object, nint method) { }

	public virtual void Invoke(VisualElement ve, ref LayoutNode node, float width, LayoutMeasureMode widthMode, float height, LayoutMeasureMode heightMode, out LayoutSize result) { }

}

