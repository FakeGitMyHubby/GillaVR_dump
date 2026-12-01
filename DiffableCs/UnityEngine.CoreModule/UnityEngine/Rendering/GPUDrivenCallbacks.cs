namespace UnityEngine.Rendering;

internal static class GPUDrivenCallbacks
{

	public static void InvokeGPUDrivenLODGroupDataNativeCallback(nint nativeDataPtr, GPUDrivenLODGroupDataCallback callback) { }

	public static void InvokeGPUDrivenRendererDataNativeCallback(nint nativeDataPtr, GPUDrivenRendererDataCallback callback) { }

	public static void InvokeOnFetchMeshesData(nint nativeDataPtr, GPUDrivenFetchMeshesDataCallback callback) { }

}

