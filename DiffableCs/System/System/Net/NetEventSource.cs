namespace System.Net;

internal sealed class NetEventSource : EventSource
{
	private struct ContextFlagMapping
	{
		public readonly GssFlags GssFlags; //Field offset: 0x0
		public readonly ContextFlagsPal ContextFlag; //Field offset: 0x4

		public ContextFlagMapping(GssFlags gssFlag, ContextFlagsPal contextFlag) { }

	}

	public static readonly NetEventSource Log; //Field offset: 0x0
	private const int AcceptSecuritContextId = null; //Field offset: 0x0
	private const int SecurityContextInputBuffersId = null; //Field offset: 0x0
	private const int SecurityContextInputBufferId = null; //Field offset: 0x0
	private const int InitializeSecurityContextId = null; //Field offset: 0x0
	private const int AcquireCredentialsHandleId = null; //Field offset: 0x0
	private const int AcquireDefaultCredentialId = null; //Field offset: 0x0
	private const int SspiPackageNotFoundId = null; //Field offset: 0x0
	private const int EnumerateSecurityPackagesId = null; //Field offset: 0x0
	private const int DumpArrayEventId = null; //Field offset: 0x0
	private const int OperationReturnedSomethingId = null; //Field offset: 0x0
	private const int CriticalFailureEventId = null; //Field offset: 0x0
	private const int InfoEventId = null; //Field offset: 0x0
	private const int AssociateEventId = null; //Field offset: 0x0
	private const int ExitEventId = null; //Field offset: 0x0
	private const int EnterEventId = null; //Field offset: 0x0
	private const int MaxDumpSize = null; //Field offset: 0x0
	private const string NoParameters = null; //Field offset: 0x0
	private const string StaticMethodObject = null; //Field offset: 0x0
	private const string NullInstance = null; //Field offset: 0x0
	private const string MissingMember = null; //Field offset: 0x0
	private const int ErrorEventId = null; //Field offset: 0x0
	private const int NextAvailableEventId = null; //Field offset: 0x0

	public static bool IsEnabled
	{
		 get { } //Length: 100
	}

	private static NetEventSource() { }

	public NetEventSource() { }

	private void Associate(string thisOrContextObject, string memberName, string first, string second) { }

	public static void Associate(object thisOrContextObject, object first, object second, string memberName = null) { }

	public static void Associate(object first, object second, string memberName = null) { }

	private void CriticalFailure(string thisOrContextObject, string memberName, string message) { }

	private static void DebugValidateArg(FormattableString arg) { }

	private static void DebugValidateArg(object arg) { }

	private void DumpBuffer(string thisOrContextObject, string memberName, byte[] buffer) { }

	public static void DumpBuffer(object thisOrContextObject, nint bufferPtr, int count, string memberName = null) { }

	public static void DumpBuffer(object thisOrContextObject, byte[] buffer, string memberName = null) { }

	public static void DumpBuffer(object thisOrContextObject, byte[] buffer, int offset, int count, string memberName = null) { }

	public static void Enter(object thisOrContextObject, object arg0, object arg1, string memberName = null) { }

	public static void Enter(object thisOrContextObject, object arg0, string memberName = null) { }

	public static void Enter(object thisOrContextObject, object arg0, object arg1, object arg2, string memberName = null) { }

	private void Enter(string thisOrContextObject, string memberName, string parameters) { }

	public static void Enter(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	public static void Error(object thisOrContextObject, FormattableString formattableString, string memberName = null) { }

	public static void Error(object thisOrContextObject, object message, string memberName = null) { }

	private void ErrorMessage(string thisOrContextObject, string memberName, string message) { }

	private void Exit(string thisOrContextObject, string memberName, string result) { }

	public static void Exit(object thisOrContextObject, object arg0, object arg1, string memberName = null) { }

	public static void Exit(object thisOrContextObject, object arg0, string memberName = null) { }

	public static void Exit(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	public static void Fail(object thisOrContextObject, FormattableString formattableString, string memberName = null) { }

	public static void Fail(object thisOrContextObject, object message, string memberName = null) { }

	private static string Format(FormattableString s) { }

	public static object Format(object value) { }

	public static bool get_IsEnabled() { }

	public static int GetHashCode(object value) { }

	public static string IdOf(object value) { }

	public static void Info(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	private void Info(string thisOrContextObject, string memberName, string message) { }

	public static void Info(object thisOrContextObject, object message, string memberName = null) { }

	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4) { }

	private void WriteEvent(int eventId, string arg1, string arg2, byte[] arg3) { }

	private void WriteEvent(int eventId, string arg1, int arg2, int arg3, int arg4) { }

	private void WriteEvent(int eventId, string arg1, int arg2, string arg3) { }

	private void WriteEvent(int eventId, string arg1, string arg2, int arg3) { }

	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, int arg4) { }

}

