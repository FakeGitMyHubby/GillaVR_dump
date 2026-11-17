namespace UnityEngine.UIElements.UIR;

internal delegate MeshGenerationCallback
{

	public MeshGenerationCallback(object object, nint method) { }

	public virtual void Invoke(MeshGenerationContext meshGenerationContext, object userData) { }

}

