namespace System.Net;

internal sealed class NetEventSource : EventSource
{
	[IsReadOnly]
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

	[Event(3, Level = 4, Keywords = 1, Message = "[{2}]<-->[{3}]")]
	private void Associate(string thisOrContextObject, string memberName, string first, string second) { }

	[NonEvent]
	public static void Associate(object thisOrContextObject, object first, object second, string memberName = null) { }

	[NonEvent]
	public static void Associate(object first, object second, string memberName = null) { }

	[Event(6, Level = 1, Keywords = 2)]
	private void CriticalFailure(string thisOrContextObject, string memberName, string message) { }

	[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
	private static void DebugValidateArg(FormattableString arg) { }

	[Conditional("DEBUG_NETEVENTSOURCE_MISUSE")]
	private static void DebugValidateArg(object arg) { }

	[Event(7, Level = 5, Keywords = 2)]
	private void DumpBuffer(string thisOrContextObject, string memberName, byte[] buffer) { }

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, nint bufferPtr, int count, string memberName = null) { }

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, byte[] buffer, string memberName = null) { }

	[NonEvent]
	public static void DumpBuffer(object thisOrContextObject, byte[] buffer, int offset, int count, string memberName = null) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, string memberName = null) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, string memberName = null) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, object arg0, object arg1, object arg2, string memberName = null) { }

	[Event(1, Level = 4, Keywords = 4)]
	private void Enter(string thisOrContextObject, string memberName, string parameters) { }

	[NonEvent]
	public static void Enter(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[NonEvent]
	public static void Error(object thisOrContextObject, FormattableString formattableString, string memberName = null) { }

	[NonEvent]
	public static void Error(object thisOrContextObject, object message, string memberName = null) { }

	[Event(5, Level = 3, Keywords = 1)]
	private void ErrorMessage(string thisOrContextObject, string memberName, string message) { }

	[Event(2, Level = 4, Keywords = 4)]
	private void Exit(string thisOrContextObject, string memberName, string result) { }

	[NonEvent]
	public static void Exit(object thisOrContextObject, object arg0, object arg1, string memberName = null) { }

	[NonEvent]
	public static void Exit(object thisOrContextObject, object arg0, string memberName = null) { }

	[NonEvent]
	public static void Exit(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[NonEvent]
	public static void Fail(object thisOrContextObject, FormattableString formattableString, string memberName = null) { }

	[NonEvent]
	public static void Fail(object thisOrContextObject, object message, string memberName = null) { }

	[NonEvent]
	private static string Format(FormattableString s) { }

	[NonEvent]
	public static object Format(object value) { }

	public static bool get_IsEnabled() { }

	[NonEvent]
	public static int GetHashCode(object value) { }

	[NonEvent]
	public static string IdOf(object value) { }

	[NonEvent]
	public static void Info(object thisOrContextObject, FormattableString formattableString = null, string memberName = null) { }

	[Event(4, Level = 4, Keywords = 1)]
	private void Info(string thisOrContextObject, string memberName, string message) { }

	[NonEvent]
	public static void Info(object thisOrContextObject, object message, string memberName = null) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, byte[] arg3) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, int arg2, int arg3, int arg4) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, int arg2, string arg3) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, int arg3) { }

	[NonEvent]
	private void WriteEvent(int eventId, string arg1, string arg2, string arg3, int arg4) { }

}

