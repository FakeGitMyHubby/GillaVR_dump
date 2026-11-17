namespace System.Diagnostics.Tracing;

[Flags]
public enum EventKeywords : long
{
	None = null,
	All = null,
	MicrosoftTelemetry = null,
	WdiContext = null,
	WdiDiagnostic = null,
	Sqm = null,
	AuditFailure = null,
	AuditSuccess = null,
	CorrelationHint = null,
	EventLogClassic = null,
}

