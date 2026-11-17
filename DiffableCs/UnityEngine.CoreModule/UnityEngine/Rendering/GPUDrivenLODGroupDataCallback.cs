namespace UnityEngine.Rendering;

internal delegate GPUDrivenLODGroupDataCallback
{

	public GPUDrivenLODGroupDataCallback(object object, nint method) { }

	public virtual void Invoke(in GPUDrivenLODGroupData lodGroupData) { }

}

