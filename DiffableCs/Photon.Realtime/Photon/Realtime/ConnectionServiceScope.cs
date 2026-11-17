namespace Photon.Realtime;

public class ConnectionServiceScope : IEnumerator<object>
{
	private CancellationTokenSource cancellationTokenSource; //Field offset: 0x10

	public ConnectionServiceScope(RealtimeClient client, AsyncConfig config = null) { }

	public void Dispose() { }

}

