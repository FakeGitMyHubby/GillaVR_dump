namespace Fusion;

public struct RpcInvokeInfo
{
	public RpcLocalInvokeResult LocalInvokeResult; //Field offset: 0x0
	public RpcSendMessageResult SendMessageResult; //Field offset: 0x4
	public int PayloadSize; //Field offset: 0x8

	public RpcSendCullResult SendCullResult
	{
		 get { } //Length: 8
	}

	public RpcSendResult SendResult
	{
		 get { } //Length: 8
	}

	public static RpcInvokeInfo Create(RpcLocalInvokeResult local, RpcSendMessageResult remote, int payloadSize) { }

	public RpcSendCullResult get_SendCullResult() { }

	public RpcSendResult get_SendResult() { }

	public override string ToString() { }

}

