namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[IsReadOnly]
internal struct ResourceReaderData
{
	public readonly int passId; //Field offset: 0x0
	public readonly int inputSlot; //Field offset: 0x4

	public ResourceReaderData(int _passId, int _inputSlot) { }

}

