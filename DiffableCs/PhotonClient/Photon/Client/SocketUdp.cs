namespace Photon.Client;

public class SocketUdp : PhotonSocket, IEnumerable<KeyValue<TKey, TValue>>
{
	private Socket sock; //Field offset: 0x60
	private readonly object syncer; //Field offset: 0x68
	private readonly object sendLockObject; //Field offset: 0x70

	[Preserve]
	public SocketUdp(PeerBase npeer) { }

	[CompilerGenerated]
	private void <Connect>b__7_0(object _) { }

	private void CloseSocketSafely() { }

	public override bool Connect() { }

	public override bool Disconnect() { }

	public void Dispose() { }

	internal void DnsAndConnect() { }

	protected override void Finalize() { }

	public override PhotonSocketError Receive(out byte[] data) { }

	public void ReceiveLoop() { }

	public override PhotonSocketError Send(byte[] data, int length) { }

}

