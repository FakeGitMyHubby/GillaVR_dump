namespace Fusion;

[Obsolete]
public struct RpcSendResult
{
	public RpcSendMessageResult Result; //Field offset: 0x0
	public int MessageSize; //Field offset: 0x4

	[IsReadOnly]
	public override string ToString() { }

}

