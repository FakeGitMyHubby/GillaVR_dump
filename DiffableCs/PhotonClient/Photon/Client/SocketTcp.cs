namespace Photon.Client;

public class SocketTcp : PhotonSocket, T
{
	private Socket sock; //Field offset: 0x60
	private readonly object syncer; //Field offset: 0x68

	public SocketTcp(PeerBase npeer) { }

	public override bool Connect() { }

	public override bool Disconnect() { }

	public void Dispose() { }

	internal void DnsAndConnect() { }

	protected override void Finalize() { }

	public override PhotonSocketError Receive(out byte[] data) { }

	public void ReceiveLoop() { }

	public override PhotonSocketError Send(byte[] data, int length) { }

}

