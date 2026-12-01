namespace Photon.Realtime;

public abstract class PhotonPing : PlayFabRequestEvent<CreateBuildWithManagedContainerRequest>
{
	private static readonly Random RandomIdProvider; //Field offset: 0x0
	public string DebugString; //Field offset: 0x10
	public bool Successful; //Field offset: 0x18
	protected internal bool GotResult; //Field offset: 0x19
	protected internal int PingLength; //Field offset: 0x1C
	protected internal byte[] PingBytes; //Field offset: 0x20
	protected internal byte PingId; //Field offset: 0x28

	private static PhotonPing() { }

	protected PhotonPing() { }

	public abstract void Dispose() { }

	public abstract bool Done() { }

	protected internal void Init() { }

	public abstract bool StartPing(string ip) { }

}

