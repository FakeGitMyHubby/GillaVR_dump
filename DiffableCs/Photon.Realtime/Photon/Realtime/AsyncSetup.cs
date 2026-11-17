namespace Photon.Realtime;

public class AsyncSetup
{
	[Obsolete("Replaced by Application.exitCancellationToken")]
	public static CancellationTokenSource GlobalCancellationSource; //Field offset: 0x0

	private static AsyncSetup() { }

	public AsyncSetup() { }

	public static CancellationTokenSource CreateLinkedSource(CancellationToken token) { }

	[RuntimeInitializeOnLoadMethod(1)]
	public static void Startup() { }

}

