namespace UnityEngine.Rendering.UnifiedRayTracing;

internal static class GraphicsHelpers
{

	public static long MaxGraphicsBufferSizeInBytes
	{
		 get { } //Length: 8
	}

	public static float MaxGraphicsBufferSizeInGigaBytes
	{
		 get { } //Length: 40
	}

	public static void CopyBuffer(ComputeShader copyShader, CommandBuffer cmd, GraphicsBuffer src, int srcOffsetInDWords, GraphicsBuffer dst, int dstOffsetInDwords, int sizeInDWords) { }

	public static void CopyBuffer(ComputeShader copyShader, GraphicsBuffer src, int srcOffsetInDWords, GraphicsBuffer dst, int dstOffsetInDwords, int sizeInDwords) { }

	public static int DivUp(int x, int y) { }

	public static int DivUp(int x, uint y) { }

	public static uint DivUp(uint x, uint y) { }

	public static uint3 DivUp(uint3 x, uint3 y) { }

	public static void Flush(CommandBuffer cmd) { }

	public static long get_MaxGraphicsBufferSizeInBytes() { }

	public static float get_MaxGraphicsBufferSizeInGigaBytes() { }

	public static bool ReallocateBuffer(ComputeShader copyShader, int oldCapacity, int newCapacity, int elementSizeInBytes, ref GraphicsBuffer buffer) { }

}

