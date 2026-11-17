namespace Photon.Realtime;

public interface IOnMessageCallback
{

	public void OnMessage(bool isRawMessage, object message) { }

}

