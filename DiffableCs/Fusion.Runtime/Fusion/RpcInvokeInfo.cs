namespace Fusion;

public struct RpcInvokeInfo
{
	public RpcLocalInvokeResult LocalInvokeResult; //Field offset: 0x0
	public RpcSendMessageResult SendMessageResult; //Field offset: 0x4
	public int PayloadSize; //Field offset: 0x8

	[Obsolete("No longer used", True)]
	public RpcSendCullResult SendCullResult
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	[Obsolete("No longer used", True)]
	public RpcSendResult SendResult
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public static RpcInvokeInfo Create(RpcLocalInvokeResult local, RpcSendMessageResult remote, int payloadSize) { }

	[IsReadOnly]
	public RpcSendCullResult get_SendCullResult() { }

	[IsReadOnly]
	public RpcSendResult get_SendResult() { }

	[IsReadOnly]
	public override string ToString() { }

}

