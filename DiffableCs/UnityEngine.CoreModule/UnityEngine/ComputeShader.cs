namespace UnityEngine;

[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Graphics/RayTracing/RayTracingAccelerationStructure.h")]
[UsedByNativeCode]
public sealed class ComputeShader : Object
{

	public LocalKeywordSpace keywordSpace
	{
		 get { } //Length: 128
	}

	public string[] shaderKeywords
	{
		 set { } //Length: 4
	}

	private ComputeShader() { }

	[FreeFunction("ComputeShaderScripting::DisableKeyword", HasExplicitThis = True)]
	public void DisableKeyword(string keyword) { }

	private static void DisableKeyword_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	[NativeName("DispatchComputeShader")]
	public void Dispatch(int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	private static void Dispatch_Injected(nint _unity_self, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[FreeFunction("ComputeShaderScripting::EnableKeyword", HasExplicitThis = True)]
	public void EnableKeyword(string keyword) { }

	private static void EnableKeyword_Injected(nint _unity_self, ref ManagedSpanWrapper keyword) { }

	[NativeMethod(Name = "ComputeShaderScripting::FindKernel", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	[RequiredByNativeCode]
	public int FindKernel(string name) { }

	private static int FindKernel_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	public LocalKeywordSpace get_keywordSpace() { }

	private static void get_keywordSpace_Injected(nint _unity_self, out LocalKeywordSpace ret) { }

	[NativeMethod(Name = "ComputeShaderScripting::GetKernelThreadGroupSizes", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void GetKernelThreadGroupSizes(int kernelIndex, out uint x, out uint y, out uint z) { }

	private static void GetKernelThreadGroupSizes_Injected(nint _unity_self, int kernelIndex, out uint x, out uint y, out uint z) { }

	[FreeFunction(Name = "ComputeShaderScripting::HasKernel", HasExplicitThis = True)]
	public bool HasKernel(string name) { }

	private static bool HasKernel_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetBuffer", HasExplicitThis = True)]
	private void Internal_SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer) { }

	private static void Internal_SetBuffer_Injected(nint _unity_self, int kernelIndex, int nameID, nint buffer) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetBuffer", HasExplicitThis = True)]
	private void Internal_SetGraphicsBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	private static void Internal_SetGraphicsBuffer_Injected(nint _unity_self, int kernelIndex, int nameID, nint buffer) { }

	public void set_shaderKeywords(string[] value) { }

	public void SetBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	public void SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer) { }

	public void SetConstantBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetConstantBuffer", HasExplicitThis = True)]
	private void SetConstantComputeBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	private static void SetConstantComputeBuffer_Injected(nint _unity_self, int nameID, nint buffer, int offset, int size) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<int>", HasExplicitThis = True)]
	public void SetInt(int nameID, int val) { }

	private static void SetInt_Injected(nint _unity_self, int nameID, int val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<int>", HasExplicitThis = True)]
	private void SetIntArray(int nameID, int[] values) { }

	private static void SetIntArray_Injected(nint _unity_self, int nameID, ref ManagedSpanWrapper values) { }

	public void SetInts(int nameID, int[] values) { }

	[FreeFunction("ComputeShaderScripting::SetShaderKeywords", HasExplicitThis = True)]
	private void SetShaderKeywords(string[] names) { }

	private static void SetShaderKeywords_Injected(nint _unity_self, string[] names) { }

}

