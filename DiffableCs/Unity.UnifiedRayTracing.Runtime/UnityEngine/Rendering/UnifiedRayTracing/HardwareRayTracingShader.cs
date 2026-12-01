namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class HardwareRayTracingShader : PlayFabRequestEvent<DeleteLeaderboardEntriesRequest>
{
	private readonly RayTracingShader m_Shader; //Field offset: 0x10
	private readonly string m_ShaderDispatchFuncName; //Field offset: 0x18

	internal HardwareRayTracingShader(RayTracingShader shader, string dispatchFuncName, GraphicsBuffer unused) { }

	public void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, uint width, uint height, uint depth) { }

	public void Dispatch(CommandBuffer cmd, GraphicsBuffer scratchBuffer, GraphicsBuffer argsBuffer) { }

	public uint3 GetThreadGroupSizes() { }

	public ulong GetTraceScratchBufferRequiredSizeInBytes(uint width, uint height, uint depth) { }

	public void SetAccelerationStructure(CommandBuffer cmd, string name, IRayTracingAccelStruct accelStruct) { }

	public void SetBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer) { }

	public void SetBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer) { }

	public void SetConstantBufferParam(CommandBuffer cmd, int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public void SetConstantBufferParam(CommandBuffer cmd, int nameID, ComputeBuffer buffer, int offset, int size) { }

	public void SetFloatParam(CommandBuffer cmd, int nameID, float val) { }

	public void SetIntParam(CommandBuffer cmd, int nameID, int val) { }

	public void SetMatrixParam(CommandBuffer cmd, int nameID, Matrix4x4 val) { }

	public void SetTextureParam(CommandBuffer cmd, int nameID, RenderTargetIdentifier rt) { }

	public void SetVectorParam(CommandBuffer cmd, int nameID, Vector4 val) { }

}

