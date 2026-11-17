namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassInputData: Res({resource.index})")]
[IsReadOnly]
internal struct PassInputData
{
	public readonly ResourceHandle resource; //Field offset: 0x0

	public PassInputData(in ResourceHandle resource) { }

}

