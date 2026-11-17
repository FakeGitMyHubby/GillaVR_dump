namespace UnityEngine.Rendering;

[RequiredByNativeCode]
internal static class GPUDrivenCallbacks
{

	[RequiredByNativeCode(GenerateProxy = True)]
	public static void InvokeGPUDrivenLODGroupDataNativeCallback(nint nativeDataPtr, GPUDrivenLODGroupDataCallback callback) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	public static void InvokeGPUDrivenRendererDataNativeCallback(nint nativeDataPtr, GPUDrivenRendererDataCallback callback) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	public static void InvokeOnFetchMeshesData(nint nativeDataPtr, GPUDrivenFetchMeshesDataCallback callback) { }

}

