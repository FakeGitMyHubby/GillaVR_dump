namespace UnityEngine.UIElements.Layout;

internal delegate InvokeBaselineFunctionDelegate
{

	public InvokeBaselineFunctionDelegate(object object, nint method) { }

	public virtual float Invoke(ref LayoutNode node, float width, float height) { }

}

