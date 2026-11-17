namespace Photon.Realtime;

public struct ServerPorts
{
	public ushort NameServer; //Field offset: 0x0
	public ushort MasterServer; //Field offset: 0x2
	public ushort GameServer; //Field offset: 0x4

	public ushort Get(ServerConnection serverType) { }

}

