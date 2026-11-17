namespace UnityEngine.UIElements.Layout;

[UnmanagedFunctionPointer(2)]
internal delegate InvokeBaselineFunctionDelegate
{

	public InvokeBaselineFunctionDelegate(object object, nint method) { }

	public virtual float Invoke(ref LayoutNode node, float width, float height) { }

}

