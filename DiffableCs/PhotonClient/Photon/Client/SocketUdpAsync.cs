namespace Photon.Client;

public class SocketUdpAsync : PhotonSocket, T
{
	private Socket sock; //Field offset: 0x60
	private SocketAsyncEventArgs receiveArgs; //Field offset: 0x68
	private readonly object syncer; //Field offset: 0x70
	private readonly object sendLockObject; //Field offset: 0x78

	[Preserve]
	public SocketUdpAsync(PeerBase npeer) { }

	[CompilerGenerated]
	private void <Connect>b__8_0(object _) { }

	private void CloseSocketSafely() { }

	public override bool Connect() { }

	public override bool Disconnect() { }

	public void Dispose() { }

	internal void DnsAndConnect() { }

	protected override void Finalize() { }

	private void OnReceiveCompleted(object sender, SocketAsyncEventArgs args) { }

	private bool ProcessReceive(SocketAsyncEventArgs args) { }

	public override PhotonSocketError Receive(out byte[] data) { }

	private void ReceiveAsyncLoop() { }

	public override PhotonSocketError Send(byte[] data, int length) { }

	public void StartReceive() { }

}

