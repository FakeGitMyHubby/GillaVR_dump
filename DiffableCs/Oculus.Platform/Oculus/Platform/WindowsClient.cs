namespace Oculus.Platform;

public class WindowsClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public string accessToken; //Field offset: 0x10
		public string appId; //Field offset: 0x18
		public string runtimeMode; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		internal void <AsyncInitialize>b__0() { }

	}

	[CompilerGenerated]
	private struct <Gen>d__8 : IEnumerable<KeyValuePair<K, V>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Message> <>t__builder; //Field offset: 0x8
		public Request <>4__this; //Field offset: 0x20
		private TaskAwaiter<Message> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string DllName = null; //Field offset: 0x0
	private static TaskCompletionSource<HorizonStatus> initTaskCompletionSource; //Field offset: 0x0
	private const string IncompatibleRuntimeMessage = null; //Field offset: 0x0
	private static HorizonStatus initStatus; //Field offset: 0x8
	private static bool runtimeIncompatible; //Field offset: 0x10

	public WindowsClient() { }

	[AsyncStateMachine(typeof(<AsyncInitialize>d__11))]
	public static Task<HorizonStatus> AsyncInitialize(string appId, string runtimeMode, string accessToken) { }

	public static int GetMessageCount(ulong sessionID) { }

	public static int GetResponseCount() { }

	public static string GetStringFromIntPtr(nint ptr) { }

	public static int hzpsdk_GetMessageCount(ulong sessionID) { }

	public static int hzpsdk_Initialize(string appId, string platform, string extraSettingsJson) { }

	public static ulong hzpsdk_MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie) { }

	public static nint hzpsdk_PopMessage(ulong sessionID, bool yield) { }

	public static HorizonStatus Initialize(string appId, string runtimeMode, string accessToken) { }

	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie) { }

	public static Message PopMessage(ulong sessionID, bool yield) { }

	public static Message PopResponse(bool yield) { }

	private static bool ProbeRuntime(int timeoutMs) { }

	private static void ThrowIfRuntimeIncompatible() { }

}

