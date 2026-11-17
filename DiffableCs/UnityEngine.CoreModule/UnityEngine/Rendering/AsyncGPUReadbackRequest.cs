namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/Texture.h")]
[NativeHeader("Runtime/Graphics/AsyncGPUReadbackManaged.h")]
[UsedByNativeCode]
public struct AsyncGPUReadbackRequest
{
	internal nint m_Ptr; //Field offset: 0x0
	internal int m_Version; //Field offset: 0x8

	public bool done
	{
		 get { } //Length: 60
	}

	public bool hasError
	{
		 get { } //Length: 60
	}

	public int layerCount
	{
		 get { } //Length: 60
	}

	public int layerDataSize
	{
		 get { } //Length: 60
	}

	public bool get_done() { }

	public bool get_hasError() { }

	public int get_layerCount() { }

	public int get_layerDataSize() { }

	public NativeArray<T> GetData(int layer = null) { }

	private nint GetDataRaw(int layer) { }

	private int GetLayerCount() { }

	private int GetLayerDataSize() { }

	private bool HasError() { }

	[RequiredByNativeCode]
	private static void InvokeCallback(Action<AsyncGPUReadbackRequest> callback, AsyncGPUReadbackRequest obj) { }

	private bool IsDone() { }

	internal void SetScriptingCallback(Action<AsyncGPUReadbackRequest> callback) { }

	public void WaitForCompletion() { }

}

