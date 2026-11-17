namespace Oculus.Platform;

public class AndroidClient
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public string AppID; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <InitAsync>b__0() { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private static TaskCompletionSource<HorizonStatus> initTaskCompletionSource; //Field offset: 0x0
	private static HorizonStatus initStatus; //Field offset: 0x8
	private static ulong globalSessionID; //Field offset: 0x10
	private static AndroidJavaObject javaBridge; //Field offset: 0x18

	public AndroidClient() { }

	public static int GetMessageCount(ulong sessionID) { }

	public static int GetResponseCount() { }

	public static ulong GlobalSession() { }

	[AsyncStateMachine(typeof(<InitAsync>d__5))]
	public static Task<HorizonStatus> InitAsync(string AppID) { }

	public static HorizonStatus Initialize(string AppID) { }

	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie) { }

	public static ulong MakeSession(string module, string requestName, int apiVersion, string requestData, int cookie) { }

	public static Message PopMessage(ulong sessionID, bool yield) { }

	public static Message PopResponse(bool yield) { }

	public static void StopSession(ulong sessionID) { }

}

