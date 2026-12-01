namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class ComputeRayTracingShader : PlayFabRequestEvent<DeleteGroupRequest>
{
	private readonly ComputeShader m_Shader; //Field offset: 0x10
	private readonly int m_KernelIndex; //Field offset: 0x18
	private readonly int m_ComputeIndirectDispatchDimsKernelIndex; //Field offset: 0x1C
	private uint3 m_ThreadGroupSizes; //Field offset: 0x20
	private readonly GraphicsBuffer m_DispatchBuffer; //Field offset: 0x30

	internal ComputeRayTracingShader(ComputeShader shader, string dispatchFuncName, GraphicsBuffer dispatchBuffer) { }

	public void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, GraphicsBuffer argsBuffer) { }

	public void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, uint width, uint height, uint depth) { }

	internal void DispatchIndirect(CommandBuffer cmd, GraphicsBuffer scratchBuffer, GraphicsBuffer argsBuffer) { }

	public uint3 GetThreadGroupSizes() { }

	public ulong GetTraceScratchBufferRequiredSizeInBytes(uint width, uint height, uint depth) { }

	public void SetAccelerationStructure(CommandBuffer cmd, string name, IRayTracingAccelStruct accelStruct) { }

	public void SetBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer) { }

	public void SetBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer) { }

	public void SetConstantBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public void SetConstantBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer, int offset, int size) { }

	public void SetFloatParam(CommandBuffer cmd, int nameID, float val) { }

	internal void SetIndirectDispatchDimensions(CommandBuffer cmd, GraphicsBuffer argsBuffer) { }

	public void SetIntParam(CommandBuffer cmd, int nameID, int val) { }

	public void SetMatrixParam(CommandBuffer cmd, int nameID, Matrix4x4 val) { }

	public void SetTextureParam(CommandBuffer cmd, int nameID, RenderTargetIdentifier rt) { }

	public void SetVectorParam(CommandBuffer cmd, int nameID, Vector4 val) { }

}

