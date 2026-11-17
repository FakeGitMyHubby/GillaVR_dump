namespace UnityEngine.Rendering.UnifiedRayTracing;

public static class RayTracingHelper
{
	public const Target ScratchBufferTarget = null; //Field offset: 0x0

	public static GraphicsBuffer CreateDispatchIndirectBuffer() { }

	public static GraphicsBuffer CreateScratchBufferForBuild(IRayTracingAccelStruct accelStruct) { }

	public static GraphicsBuffer CreateScratchBufferForBuildAndDispatch(IRayTracingAccelStruct accelStruct, IRayTracingShader shader, uint dispatchWidth, uint dispatchHeight, uint dispatchDepth) { }

	public static GraphicsBuffer CreateScratchBufferForTrace(IRayTracingShader shader, uint dispatchWidth, uint dispatchHeight, uint dispatchDepth) { }

	public static void ResizeScratchBufferForBuild(IRayTracingAccelStruct accelStruct, ref GraphicsBuffer scratchBuffer) { }

	public static void ResizeScratchBufferForTrace(IRayTracingShader shader, uint dispatchWidth, uint dispatchHeight, uint dispatchDepth, ref GraphicsBuffer scratchBuffer) { }

}

