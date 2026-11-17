namespace UnityEngine.Rendering;

internal delegate GPUDrivenFetchMeshesDataCallback
{

	public GPUDrivenFetchMeshesDataCallback(object object, nint method) { }

	public virtual void Invoke(NativeArray<EntityId> meshIDs, NativeArray<GPUDrivenMeshData> meshDatas, NativeArray<int> subMeshOffsets, NativeArray<GPUDrivenSubMesh> subMeshDatas) { }

}

