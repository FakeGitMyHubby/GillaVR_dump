//Type is in global namespace

[IsReadOnly]
internal struct RpcMeta
{
	public readonly uint Key; //Field offset: 0x0
	public readonly Type DeclaringType; //Field offset: 0x8
	public readonly int Sources; //Field offset: 0x10
	public readonly int Targets; //Field offset: 0x14
	public readonly RpcInvokeDelegate Invoke; //Field offset: 0x18

	public RpcMeta(uint key, Type declaringType, int sources, int targets, RpcInvokeDelegate invoke) { }

}

