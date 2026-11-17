namespace Oculus.Platform;

public class PlatformClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0`1
	{
		public string methodName; //Field offset: 0x0
		public T result; //Field offset: 0x0
		public Exception exception; //Field offset: 0x0
		public bool completed; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal void <ExecuteAndWait>b__0(Message<T> msg) { }

	}


	public PlatformClient() { }

	public static int GetMessageCount(ulong sessionID) { }

	public static int GetResponseCount() { }

	public static ulong GlobalSession() { }

	[AsyncStateMachine(typeof(<InitAsync>d__1))]
	public static Task<HorizonStatus> InitAsync(string AppID, string runtimeMode = null, string accessToken = null) { }

	public static HorizonStatus Initialize(string AppID, string runtimeMode = null, string accessToken = null) { }

	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie) { }

	public static ulong MakeSession(string module, string requestName, int apiVersion, string requestData, int cookie) { }

	public static Message PopMessage(ulong sessionID, bool yield) { }

	public static Message PopResponse(bool yield) { }

	public static void StopSession(ulong sessionID) { }

}

