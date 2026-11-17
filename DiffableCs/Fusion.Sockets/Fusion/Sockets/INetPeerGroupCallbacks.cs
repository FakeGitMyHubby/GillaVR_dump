namespace Fusion.Sockets;

public interface INetPeerGroupCallbacks
{

	public List<nint> DeliverList
	{
		 get { } //Length: 0
	}

	public ReadBuffer ReadBuffer
	{
		 get { } //Length: 0
	}

	public List<nint> get_DeliverList() { }

	public ReadBuffer get_ReadBuffer() { }

	public void OnConnected(NetConnection* connection) { }

	public void OnConnectionAttempt(NetConnection* connection, int attempts, int totalConnectAttempts) { }

	public void OnConnectionFailed(NetAddress address, NetConnectFailedReason reason) { }

	public OnConnectionRequestReply OnConnectionRequest(NetAddress remoteAddress, byte[] token, byte[] uniqueId) { }

	public void OnDisconnected(NetConnection* connection, NetDisconnectReason reason) { }

	public bool OnNotifyData(NetConnection* connection, ReadBuffer buffer) { }

	public void OnNotifyDataDelivered(NetConnection* connection, in NetNotifyDataInfo info) { }

	public void OnNotifyDataLost(NetConnection* connection, in NetNotifyDataInfo info) { }

	public void OnRejoinRequest(string sessionId) { }

	public void OnReliableData(NetConnection* connection, ReadOnlySpan<byte> data) { }

	public void OnReliableDataProgress(NetConnection* connection, ReadOnlySpan<byte> data, int fragmentNum, int fragmentCount) { }

	public void OnUnconnectedData(NetBitBuffer* buffer) { }

	public void OnUnreliableData(NetConnection* connection, NetBitBuffer* buffer) { }

}

