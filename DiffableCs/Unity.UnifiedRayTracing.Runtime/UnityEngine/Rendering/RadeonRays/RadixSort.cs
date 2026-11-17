namespace UnityEngine.Rendering.RadeonRays;

internal class RadixSort
{
	private const uint kKeysPerThread = null; //Field offset: 0x0
	private const uint kGroupSize = null; //Field offset: 0x0
	private const uint kKeysPerGroup = null; //Field offset: 0x0
	private const int kNumBitsPerPass = null; //Field offset: 0x0
	private readonly ComputeShader shaderBitHistogram; //Field offset: 0x10
	private readonly int kernelBitHistogram; //Field offset: 0x18
	private readonly ComputeShader shaderScatter; //Field offset: 0x20
	private readonly int kernelScatter; //Field offset: 0x28
	private readonly Scan scan; //Field offset: 0x30

	public RadixSort(RadeonRaysShaders shaders) { }

	public void Execute(CommandBuffer cmd, GraphicsBuffer buffer, uint inputKeysOffset, uint outputKeysOffset, uint inputValuesOffset, uint outputValuesOffset, uint scratchDataOffset, uint size) { }

	public static ulong GetScratchDataSizeInDwords(uint size) { }

}

