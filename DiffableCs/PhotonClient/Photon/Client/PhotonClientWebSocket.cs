namespace Photon.Client;

public class PhotonClientWebSocket : PhotonSocket
{
	private ClientWebSocket clientWebSocket; //Field offset: 0x60
	private Task sendTask; //Field offset: 0x68

	[Preserve]
	public PhotonClientWebSocket(PeerBase peerBase) { }

	private void AsyncConnectAndReceive() { }

	public override bool Connect() { }

	public override bool Disconnect() { }

	public override PhotonSocketError Receive(out byte[] data) { }

	public override PhotonSocketError Send(byte[] data, int length) { }

}

