namespace Photon.Realtime;

public class ProtocolPorts
{
	public ServerPorts Udp; //Field offset: 0x10
	public ServerPorts Tcp; //Field offset: 0x16
	public ServerPorts Ws; //Field offset: 0x1C
	public ServerPorts Wss; //Field offset: 0x22

	public ProtocolPorts() { }

	public ushort Get(ConnectionProtocol protocol, ServerConnection serverType) { }

	public void SetOldDefaults() { }

	public void SetTcpDefault() { }

	public void SetUdpDefault() { }

	public void SetUdpDefaultOld() { }

	public void SetWsDefault() { }

	public void SetWsDefaultOld() { }

	public void SetWssDefault() { }

	public void SetWssDefaultOld() { }

}

