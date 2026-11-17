namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassFragmentData: Res({resource.index}):{accessFlags}")]
[IsReadOnly]
internal struct PassFragmentData
{
	public readonly ResourceHandle resource; //Field offset: 0x0
	public readonly AccessFlags accessFlags; //Field offset: 0xC
	public readonly int mipLevel; //Field offset: 0x10
	public readonly int depthSlice; //Field offset: 0x14

	public PassFragmentData(in ResourceHandle handle, AccessFlags flags, int mipLevel, int depthSlice) { }

	public override int GetHashCode() { }

	public static bool SameSubResource(in PassFragmentData x, in PassFragmentData y) { }

}

