namespace Photon.Realtime;

public class DisconnectException : Exception
{
	public DisconnectCause Cause; //Field offset: 0x8C

	public DisconnectException(DisconnectCause cause) { }

}

