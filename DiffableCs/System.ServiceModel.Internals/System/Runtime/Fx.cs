namespace System.Runtime;

internal static class Fx
{
	private class FatalInternalException : InternalException
	{

		protected FatalInternalException(SerializationInfo info, StreamingContext context) { }

	}

	private class InternalException : SystemException
	{

		protected InternalException(SerializationInfo info, StreamingContext context) { }

	}

	private static ExceptionTrace exceptionTrace; //Field offset: 0x0
	private static EtwDiagnosticTrace diagnosticTrace; //Field offset: 0x8

	public static ExceptionTrace Exception
	{
		 get { } //Length: 192
	}

	public static EtwDiagnosticTrace Trace
	{
		 get { } //Length: 116
	}

	public static ExceptionTrace get_Exception() { }

	public static EtwDiagnosticTrace get_Trace() { }

	private static EtwDiagnosticTrace InitializeTracing() { }

	public static bool IsFatal(Exception exception) { }

	private static void UpdateLevel(EtwDiagnosticTrace trace) { }

	private static void UpdateLevel() { }

}

