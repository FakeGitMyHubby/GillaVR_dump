namespace UnityEngine.Bindings;

[IsReadOnly]
[VisibleToOtherModules]
internal struct ManagedSpanWrapper
{
	public readonly void* begin; //Field offset: 0x0
	public readonly int length; //Field offset: 0x8

	public ManagedSpanWrapper(void* begin, int length) { }

}

