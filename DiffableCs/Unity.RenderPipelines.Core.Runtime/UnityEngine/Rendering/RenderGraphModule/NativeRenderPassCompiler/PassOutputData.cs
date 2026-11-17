namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassOutputData: Res({resource.index})")]
[IsReadOnly]
internal struct PassOutputData
{
	public readonly ResourceHandle resource; //Field offset: 0x0

	public PassOutputData(in ResourceHandle resource) { }

}

