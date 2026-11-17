namespace UnityEngine.Rendering.UnifiedRayTracing;

internal class HardwareRayTracingBackend : IEnumerator<XNode>
{
	private readonly RayTracingResources m_Resources; //Field offset: 0x10

	public HardwareRayTracingBackend(RayTracingResources resources) { }

	public IRayTracingAccelStruct CreateAccelerationStructure(AccelerationStructureOptions options, ReferenceCounter counter) { }

	public IRayTracingShader CreateRayTracingShader(Object shader, string kernelName, GraphicsBuffer dispatchBuffer) { }

	public ulong GetRequiredTraceScratchBufferSizeInBytes(uint width, uint height, uint depth) { }

}

