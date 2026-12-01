namespace System.Net;

internal static class GlobalLog
{
	private static BaseLoggingObject Logobject; //Field offset: 0x0

	internal static ThreadKinds CurrentThreadKind
	{
		 get { } //Length: 8
	}

	private static GlobalLog() { }

	public static void AddToArray(string msg) { }

	public static void Assert(string message, string detailMessage) { }

	public static void Assert(bool condition, string messageFormat, object[] data) { }

	public static void Assert(string message) { }

	public static void Dump(byte[] buffer, int offset, int length) { }

	public static void Dump(byte[] buffer, int length) { }

	public static void Dump(byte[] buffer) { }

	public static void Dump(nint buffer, int offset, int length) { }

	public static void DumpArray() { }

	public static void Enter(string func) { }

	public static void Enter(string func, string parms) { }

	internal static ThreadKinds get_CurrentThreadKind() { }

	public static void Ignore(object msg) { }

	public static void Leave(string func) { }

	public static void Leave(string func, string result) { }

	public static void Leave(string func, int returnval) { }

	public static void Leave(string func, bool returnval) { }

	public static void LeaveException(string func, Exception exception) { }

	private static BaseLoggingObject LoggingInitialize() { }

	public static void Print(string msg) { }

	public static void PrintHex(string msg, object value) { }

	internal static void SetThreadSource(ThreadKinds source) { }

	internal static void ThreadContract(ThreadKinds kind, ThreadKinds allowedSources, string errorMsg) { }

	internal static void ThreadContract(ThreadKinds kind, string errorMsg) { }

}

