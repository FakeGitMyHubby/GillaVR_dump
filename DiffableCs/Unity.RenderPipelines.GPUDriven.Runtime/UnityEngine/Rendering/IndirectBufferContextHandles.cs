namespace UnityEngine.Rendering;

internal struct IndirectBufferContextHandles
{
	public BufferHandle instanceBuffer; //Field offset: 0x0
	public BufferHandle instanceInfoBuffer; //Field offset: 0xC
	public BufferHandle dispatchArgsBuffer; //Field offset: 0x18
	public BufferHandle drawArgsBuffer; //Field offset: 0x24
	public BufferHandle drawInfoBuffer; //Field offset: 0x30

	public void UseForOcclusionTest(IBaseRenderGraphBuilder builder) { }

}

