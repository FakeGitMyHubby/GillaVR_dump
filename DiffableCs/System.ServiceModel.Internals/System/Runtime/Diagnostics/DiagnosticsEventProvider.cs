namespace System.Runtime.Diagnostics;

internal abstract class DiagnosticsEventProvider : PlayFabRequestEvent<ListCertificateSummariesRequest>
{
	internal delegate EtwEnableCallback
	{

		public EtwEnableCallback(object object, nint method) { }

		public virtual void Invoke(in Guid sourceId, in int isEnabled, in byte level, in long matchAnyKeywords, in long matchAllKeywords, in void* filterData, in void* callbackContext) { }

	}

	private static WriteEventErrorCode errorCode; //Field offset: 0x80000000
	private EtwEnableCallback etwCallback; //Field offset: 0x10
	private long traceRegistrationHandle; //Field offset: 0x18
	private byte currentTraceLevel; //Field offset: 0x20
	private long anyKeywordMask; //Field offset: 0x28
	private long allKeywordMask; //Field offset: 0x30
	private bool isProviderEnabled; //Field offset: 0x38
	private Guid providerId; //Field offset: 0x3C
	private int isDisposed; //Field offset: 0x4C

	protected DiagnosticsEventProvider(Guid providerGuid) { }

	private void Deregister() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	private void EtwEnableCallBack(in Guid sourceId, in int isEnabled, in byte setLevel, in long anyKeyword, in long allKeyword, in void* filterData, in void* callbackContext) { }

	private void EtwRegister() { }

	protected override void Finalize() { }

	public bool IsEnabled() { }

	public bool IsEnabled(byte level, long keywords) { }

	public bool IsEventEnabled(ref EventDescriptor eventDescriptor) { }

	protected abstract void OnControllerCommand() { }

	public static void SetActivityId(ref Guid id) { }

	private static void SetLastError(int error) { }

	public bool WriteEvent(ref EventDescriptor eventDescriptor, EventTraceActivity eventTraceActivity, string data) { }

	protected internal bool WriteEvent(ref EventDescriptor eventDescriptor, EventTraceActivity eventTraceActivity, int dataCount, nint data) { }

}

