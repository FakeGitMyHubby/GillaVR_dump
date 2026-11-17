namespace Fusion;

[IsReadOnly]
internal struct RpcMeta
{
	public readonly uint Key; //Field offset: 0x0
	public readonly Type DeclaringType; //Field offset: 0x8
	public readonly RpcSources Sources; //Field offset: 0x10
	public readonly RpcTargets Targets; //Field offset: 0x14
	public readonly RpcInvokeDelegate Invoke; //Field offset: 0x18
	public readonly bool IsTickAligned; //Field offset: 0x20
	public readonly RpcChannel Channel; //Field offset: 0x24
	public readonly RpcInvokeLocalMode LocalInvoke; //Field offset: 0x28

	public RpcMeta(uint key, Type declaringType, RpcSources sources, RpcTargets targets, RpcChannel channel, RpcInvokeLocalMode localInvoke, bool tickAligned, RpcInvokeDelegate invoke) { }

	internal bool IsInstanceOfDeclaringType(NetworkBehaviour obj) { }

}

