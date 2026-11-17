namespace System.Runtime;

internal class ExceptionTrace
{
	private string eventSourceName; //Field offset: 0x10
	private readonly EtwDiagnosticTrace diagnosticTrace; //Field offset: 0x18

	public ExceptionTrace(string eventSourceName, EtwDiagnosticTrace diagnosticTrace) { }

	public ArgumentOutOfRangeException ArgumentOutOfRange(string paramName, object actualValue, string message) { }

	private void BreakOnException(Exception exception) { }

	private TException TraceException(TException exception) { }

	private TException TraceException(TException exception, string eventSource) { }

	public void TraceHandledException(Exception exception, TraceEventType traceEventType) { }

}

