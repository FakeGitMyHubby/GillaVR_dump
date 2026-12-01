namespace UnityEngine.UIElements.Layout;

internal delegate InvokeMeasureFunctionDelegate
{

	public InvokeMeasureFunctionDelegate(object object, nint method) { }

	public virtual void Invoke(ref LayoutNode node, float width, LayoutMeasureMode widthMode, float height, LayoutMeasureMode heightMode, ref nint exception, out LayoutSize result) { }

}

