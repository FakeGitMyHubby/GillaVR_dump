namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DebuggerDisplay("PassRandomWriteData: Res({resource.index}):{index}:{preserveCounterValue}")]
[IsReadOnly]
internal struct PassRandomWriteData
{
	public readonly ResourceHandle resource; //Field offset: 0x0
	public readonly int index; //Field offset: 0xC
	public readonly bool preserveCounterValue; //Field offset: 0x10

	public PassRandomWriteData(in ResourceHandle resource, int index, bool preserveCounterValue) { }

	public override int GetHashCode() { }

}

