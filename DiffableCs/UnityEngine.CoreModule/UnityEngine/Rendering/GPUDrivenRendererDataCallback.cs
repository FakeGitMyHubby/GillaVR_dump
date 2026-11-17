namespace UnityEngine.Rendering;

internal delegate GPUDrivenRendererDataCallback
{

	public GPUDrivenRendererDataCallback(object object, nint method) { }

	public virtual void Invoke(in GPUDrivenMeshRendererData rendererData) { }

}

